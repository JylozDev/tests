// EOS proxy - phases 2/3.
//
// Architecture: build/proxy/thunks.asm generates one exported thunk per EOS
// export, each a jmp through g_slots[i]. exports.def publishes those thunks.
// This file owns g_slots, fills it from the real SDK (*_orig.dll), then
// overwrites the slots it emulates. Nothing here is dllexported.
//
// The twelve anti-cheat core calls have no thunk, so they are defined below with
// their real names inside an extern "C" block and forward to the SxAc* bodies.
// GetSystemConfig, GetSystemRequirementStatus, Get/SetPersistentSetting and
// Reserved02 DO have thunks and reach the SxAc* bodies through kOverrides only -
// defining them here as well would be a duplicate symbol.
//
// The whole anti-cheat family is stubbed because the real SDK dereferences the
// handle as an interface struct, and ours is a static int, so any forwarded
// anti-cheat call faults.
//
// Two out parameters are lone enums, not structs, and both sit at offset 0:
//   GetSystemConfig            -> EOS_EAntiCheatCommonClientSystemConfig (flag mask)
//   GetSystemRequirementStatus -> EOS_EAntiCheatClientSystemRequirementStatus
// GetSystemRequirementStatus also takes a fourth argument, the caller's reason
// buffer. The requirement status is derived from the mask so the two agree.
// SX_SYSCONFIG overrides the mask, SX_REQSTATUS overrides the status.
//
// Completions are QUEUED and drained primarily on EOS_Platform_Tick so they land
// on the game's own tick thread. A worker thread takes over only when Tick has
// gone quiet, since some bindings swallow off-thread completions.
//
// INIT PATH: EOS_Initialize / EOS_Shutdown / EOS_GetVersion / EOS_Mercury_Initialize
// are forwarded but logged, because a failure there aborts the game before any
// overridden call runs and leaves no trace otherwise.
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>

#include <cstdarg>
#include <cstdint>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <functional>
#include <mutex>
#include <vector>

#include "slots.inc"

// Referenced by name from thunks.asm - must stay external and unmangled.
extern "C" FARPROC g_slots[kForwardCount > 0 ? kForwardCount : 1] = {};

namespace {

constexpr uint32_t kOk = 0;
constexpr uint32_t kNotFound = 6;
constexpr int32_t kApiVersion = 1;

// TPM | SecureBoot | KernelCodeIntegrity | IOMMU | StableOSVersion |
// StrictInjectionPolicy. What a normal Secure Boot machine with a TPM reports.
constexpr uint32_t kSystemConfigDefault = 0x3F;

constexpr uint32_t kStatusNotMet = 0;
constexpr uint32_t kStatusFullyMet = 2;

HMODULE g_orig = nullptr;
HANDLE g_drainThread = nullptr;
volatile bool g_stop = false;
uint32_t g_ticks = 0;
uint64_t g_lastTickMs = 0;
uint32_t g_drains = 0;
uint64_t g_notifyId = 0;
SRWLOCK g_logLock = SRWLOCK_INIT;
wchar_t g_logPath[MAX_PATH] = L"";
uint32_t g_calls = 0;
bool g_attested = false;
unsigned g_overridden = 0;

template <typename T>
T Fwd(const char* name) {
    if (!g_orig) return nullptr;
    return reinterpret_cast<T>(::GetProcAddress(g_orig, name));
}

const char* EpicId() { static const char k[] = "0002a1b2c3d4e5f6a7b8c9d0e1f2a3b4"; return k; }
const char* Puid() { static const char k[] = "0002b1c2d3e4f5a6b7c8d9e0f1a2b3c4"; return k; }
const char* LobbyId() { static const char k[] = "0002c1d2e3f4a5b6c7d8e9f0a1b2c3d4"; return k; }
const char* SessionName() { static const char k[] = "singularityx"; return k; }
const char* DisplayName() { static const char k[] = "Player"; return k; }

struct Pending {
    void (*fn)(const void*);
    std::vector<uint8_t> info;
};

std::mutex g_queueLock;
std::vector<Pending> g_queue;

void Log(const char* format, ...) {
    if (g_logPath[0] == L'\0') return;
    char line[512];
    va_list args;
    va_start(args, format);
    const int written = ::vsnprintf(line, sizeof(line) - 2, format, args);
    va_end(args);
    if (written <= 0) return;
    size_t used = static_cast<size_t>(written) < sizeof(line) - 2 ? static_cast<size_t>(written)
                                                                 : sizeof(line) - 2;
    line[used++] = '\r';
    line[used++] = '\n';
    ::AcquireSRWLockExclusive(&g_logLock);
    HANDLE file = ::CreateFileW(g_logPath, FILE_APPEND_DATA, FILE_SHARE_READ | FILE_SHARE_WRITE,
                                nullptr, OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
    if (file != INVALID_HANDLE_VALUE) {
        DWORD put = 0;
        ::WriteFile(file, line, static_cast<DWORD>(used), &put, nullptr);
        ::CloseHandle(file);
    }
    ::ReleaseSRWLockExclusive(&g_logLock);
}

// First n bytes of a caller struct, so unknown layouts are visible.
void LogHex(const char* label, const void* p, size_t n) {
    if (!p) { Log("%s <null>", label); return; }
    if (n > 192) n = 192;
    char out[3 * 192 + 1] = {};
    const uint8_t* b = static_cast<const uint8_t*>(p);
    size_t offset = 0;
    for (size_t i = 0; i < n; ++i) {
        offset += static_cast<size_t>(
            ::sprintf_s(out + offset, sizeof(out) - offset, "%02X ", b[i]));
    }
    Log("%s %s", label, out);
}

uint32_t EnvInt(const wchar_t* name, uint32_t fallback) {
    wchar_t buffer[32] = L"";
    const DWORD len = ::GetEnvironmentVariableW(name, buffer, 32);
    if (len == 0 || len >= 32) return fallback;
    return static_cast<uint32_t>(::wcstoul(buffer, nullptr, 0));
}

// Copies a short message into a caller buffer of at most capacity bytes.
void WriteReason(char* buffer, uint32_t capacity, const char* text) {
    if (!buffer || capacity == 0) return;
    const size_t len = std::strlen(text);
    const size_t take = len < capacity - 1 ? len : capacity - 1;
    std::memcpy(buffer, text, take);
    buffer[take] = '\0';
}

void Defer(void (*fn)(const void*), void* clientData, int32_t result,
           const std::function<void(uint8_t*)>& fill = nullptr) {
    if (!fn) { Log("!! Defer with null completion"); return; }
    Pending p;
    p.fn = fn;
    p.info.assign(256, 0);
    std::memcpy(p.info.data(), &result, sizeof(result));
    std::memcpy(p.info.data() + 8, &clientData, sizeof(clientData));
    if (fill) fill(p.info.data());
    {
        std::lock_guard<std::mutex> lock(g_queueLock);
        g_queue.push_back(std::move(p));
    }
    Log("queued completion fn=%p", reinterpret_cast<void*>(fn));
}

// SEH filter. Plain int, no objects, no throw - an __except expression may only
// be a constant or an integral function call, and the helper has to be visible
// at the point of use. Reports the faulting module and offset so the culprit is
// identifiable, then swallows the fault so the process survives.
static int FaultFilter(unsigned long code, void* address) {
    wchar_t module[MAX_PATH] = L"?";
    HMODULE base = nullptr;
    if (::GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS |
                                 GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
                             reinterpret_cast<LPCWSTR>(address), &base)) {
        ::GetModuleFileNameW(base, module, MAX_PATH);
    }
    const unsigned long long offset =
        base ? static_cast<unsigned long long>(reinterpret_cast<uintptr_t>(address) -
                                              reinterpret_cast<uintptr_t>(base))
             : 0ULL;
    Log("!! fault code=0x%08lX at %p (%ls+0x%llX)", code, address, module, offset);
    return EXCEPTION_EXECUTE_HANDLER;
}

// Kept separate from Drain: a __try function may not need object unwinding.
void CallOne(void (*fn)(const void*), const void* info) {
    __try {
        fn(info);
    } __except (FaultFilter(GetExceptionCode(),
                            GetExceptionInformation()->ExceptionRecord->ExceptionAddress)) {
    }
}

void Drain() {
    std::vector<Pending> batch;
    {
        std::lock_guard<std::mutex> lock(g_queueLock);
        if (g_queue.empty()) return;
        batch.swap(g_queue);
    }
    ++g_drains;
    Log("draining %zu completion(s)", batch.size());
    for (auto& p : batch) {
        CallOne(p.fn, p.info.data());
        Log("completion returned");
    }
}

DWORD WINAPI DrainThread(void*) {
    Log("drain thread up");
    while (!g_stop) {
        // Only take over once Tick has gone quiet, so completions normally land
        // on the game's own tick thread.
        if (::GetTickCount64() - g_lastTickMs > 200) Drain();
        ::Sleep(10);
    }
    Log("drain thread down");
    return 0;
}

void InitLogPath() {
    wchar_t dir[MAX_PATH] = L"";
    const DWORD len = ::GetEnvironmentVariableW(L"LOCALAPPDATA", dir, MAX_PATH);
    if (len == 0 || len >= MAX_PATH) return;
    wchar_t path[MAX_PATH] = L"";
    if (::swprintf_s(path, MAX_PATH, L"%s\\SingularityX\\logs", dir) <= 0) return;
    ::CreateDirectoryW(path, nullptr);
    if (::swprintf_s(g_logPath, MAX_PATH, L"%s\\eos-proxy.log", path) <= 0) g_logPath[0] = L'\0';
}

struct MessageOptions { int32_t apiVersion; const void* data; uint32_t dataLengthBytes; uint32_t outBufferLengthBytes; };
struct UnprotectOptions { int32_t apiVersion; const void* data; uint32_t dataLengthBytes; };
struct BeginSessionOptions { int32_t apiVersion; void* localUserId; int32_t mode; };
struct CopyIdTokenOptions { int32_t apiVersion; const char* accountId; };
struct IdToken { int32_t apiVersion; const char* accountId; const char* jsonWebToken; };
struct CopyUserAuthTokenOptions { int32_t apiVersion; };
struct AuthToken {
    int32_t apiVersion;
    const char* accountId;
    const char* accessToken;
    const char* refreshToken;
    double expiresIn;
    double expiresAt;
    const char* authType;
    const char* idToken;
    const char* refreshTokenExpiresAt;
};
struct CopyUserInfoOptions { int32_t apiVersion; const char* localUserId; const char* targetUserId; };
struct UserInfo {
    int32_t apiVersion;
    const char* userId;
    const char* country;
    const char* displayName;
    const char* preferredLanguage;
    int32_t nicknameStatus;
};
struct ConnectIdToken { int32_t apiVersion; const char* productUserId; const char* jsonWebToken; };
struct RequirementStatusOptions {
    int32_t apiVersion;
    uint32_t clientSystemConfig;   // one flag only
    uint32_t outReasonLength;
};

// Three-part base64url JWTs with a real JSON header and payload, so any consumer
// that decodes them finds structure instead of raw text.
const char* const kJwt =
    "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJzaW5nbGFyaXR5eCJ9.c2lnbmF0dXJl";

IdToken g_idToken{kApiVersion, nullptr, kJwt};
AuthToken g_authToken{kApiVersion, nullptr, "sx-access", "sx-refresh", 86400.0, 0.0, "epic", kJwt, nullptr};
UserInfo g_userInfo{kApiVersion, nullptr, "FR", nullptr, "en", 0};
ConnectIdToken g_connectToken{kApiVersion, nullptr, kJwt};
void* g_sessionMod = reinterpret_cast<void*>(0x5158);

void FillId(uint8_t* buf, const char* id) { std::memcpy(buf + 16, &id, sizeof(id)); }

// ===== init path (forwarded, logged) =========================================

static int32_t SxInitialize(const void* options) {
    LogHex("EOS_Initialize options", options, 64);
    wchar_t self[MAX_PATH] = L"";
    ::GetModuleFileNameW(::GetModuleHandleW(L"EOSSDK-Win64-Shipping.dll"), self, MAX_PATH);
    auto ver = Fwd<const char* (*)()>("EOS_GetVersion");
    Log("Initialize: canonical=%ls orig=%p realVersion=%s", self, g_orig, ver ? ver() : "(none)");
    auto f = Fwd<int32_t (*)(const void*)>("EOS_Initialize");
    Log("Initialize: EOS_Initialize=%p", reinterpret_cast<void*>(f));
    const int32_t r = f ? f(options) : -1;
    Log("EOS_Initialize -> %d (gle %lu)", r, ::GetLastError());
    return r;
}

static int32_t SxShutdown() {
    auto f = Fwd<int32_t (*)()>("EOS_Shutdown");
    const int32_t r = f ? f() : -1;
    Log("EOS_Shutdown -> %d", r);
    return r;
}

static const char* SxGetVersion() {
    auto f = Fwd<const char* (*)()>("EOS_GetVersion");
    const char* v = f ? f() : "";
    Log("EOS_GetVersion -> %s", v ? v : "(null)");
    return v;
}

static int32_t SxMercuryInit(const void* options) {
    LogHex("EOS_Mercury_Initialize options", options, 32);
    auto f = Fwd<int32_t (*)(const void*)>("EOS_Mercury_Initialize");
    const int32_t r = f ? f(options) : -1;
    Log("EOS_Mercury_Initialize -> %d", r);
    return r;
}

// ===== emulated surface ======================================================

static void SxPlatformTick(void* handle) {
    g_lastTickMs = ::GetTickCount64();
    if (++g_ticks % 300 == 1) Log("Platform_Tick #%u", g_ticks);
    Drain();
    auto fn = Fwd<void (*)(void*)>("EOS_Platform_Tick");
    if (fn) fn(handle);
}

static void* SxGetAuth(void* p) { auto f = Fwd<void* (*)(void*)>("EOS_Platform_GetAuthInterface"); return f ? f(p) : nullptr; }
static void* SxGetConnect(void* p) { auto f = Fwd<void* (*)(void*)>("EOS_Platform_GetConnectInterface"); return f ? f(p) : nullptr; }
static void* SxGetLobby(void* p) { auto f = Fwd<void* (*)(void*)>("EOS_Platform_GetLobbyInterface"); return f ? f(p) : nullptr; }
static void* SxGetSessions(void* p) { auto f = Fwd<void* (*)(void*)>("EOS_Platform_GetSessionsInterface"); return f ? f(p) : nullptr; }
static void* SxGetP2P(void* p) { auto f = Fwd<void* (*)(void*)>("EOS_Platform_GetP2PInterface"); return f ? f(p) : nullptr; }

// The real SDK returns null here without the EAC runtime loaded, which makes the
// client give up before calling anything. Hand back a static opaque handle; every
// anti-cheat stub ignores it anyway.
static bool g_forwardAc = false;
static bool g_realAc = false;

static void* SxGetAntiCheat(void* p) {
    static int s_fakeHandle = 0;
    static bool probed = false;
    static void* s_real = nullptr;
    if (!probed) {
        probed = true;
        auto f = reinterpret_cast<void* (*)(void*)>(g_orig ? ::GetProcAddress(g_orig, "EOS_Platform_GetAntiCheatClientInterface") : nullptr);
        s_real = f ? f(p) : nullptr;
        g_realAc = s_real != nullptr;
        g_forwardAc = g_realAc;
    }
    void* r = s_real ? s_real : static_cast<void*>(&s_fakeHandle);
    Log("Platform_GetAntiCheatClientInterface -> %p (%s)", r, s_real ? "real" : "fake");
    return r;
}

static void* SxPlatformCreate(const void* options) {
    LogHex("Platform_Create options", options, 32);
    auto fn = Fwd<void* (*)(const void*)>("EOS_Platform_Create");
    void* handle = fn ? fn(options) : nullptr;
    Log("Platform_Create -> %p", handle);
    return handle;
}

static void SxPlatformRelease(void* handle) {
    Log("Platform_Release");
    auto fn = Fwd<void (*)(void*)>("EOS_Platform_Release");
    if (fn) fn(handle);
}

// Epic and Product user ids carry a trailing checksum digit that our synthetic
// values do not satisfy, so the real validators reject them. Answer directly.
static int32_t SxPuidValid(const char* id) {
    Log("ProductUserId_IsValid(%s) -> %d", id ? id : "null", id ? 1 : 0);
    return id ? 1 : 0;
}

static int32_t SxEpicValid(const char* id) {
    Log("EpicAccountId_IsValid(%s) -> %d", id ? id : "null", id ? 1 : 0);
    return id ? 1 : 0;
}

static void* SxAuthLogin(void* handle, const void* options, void* clientData, void (*done)(const void*)) {
    const char* id = nullptr;
    if (options) std::memcpy(&id, static_cast<const uint8_t*>(options) + 8, sizeof(id));
    Log("Auth_Login id=%s -> Success", id ? id : "(null)");
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, EpicId()); });
    return handle;
}

static void SxAuthLogout(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
}

static int32_t SxAuthAccountCount(void*) { Log("Auth_GetLoggedInAccountsCount -> 1"); return 1; }
static const char* SxAuthAccountByIndex(void*, int32_t index) { Log("Auth_GetLoggedInAccountByIndex -> %d", index); return index == 0 ? EpicId() : nullptr; }

static uint32_t SxAuthSelectedAccount(void*, const char* localUserId, const char** outSelected) {
    Log("Auth_GetSelectedAccountId");
    if (outSelected) *outSelected = localUserId ? localUserId : EpicId();
    return kOk;
}

static uint32_t SxAuthCopyIdToken(void*, const CopyIdTokenOptions* options, IdToken** outToken) {
    if (!outToken) return kNotFound;
    g_idToken.accountId = (options && options->accountId) ? options->accountId : EpicId();
    *outToken = &g_idToken;
    Log("Auth_CopyIdToken -> synthetic token len=%zu", std::strlen(kJwt));
    return kOk;
}

static void SxAuthIdTokenRelease(IdToken*) {}

static uint32_t SxAuthCopyToken(void*, const CopyUserAuthTokenOptions*, const char* localUserId, AuthToken** out) {
    if (!out) return kNotFound;
    g_authToken.accountId = localUserId ? localUserId : EpicId();
    *out = &g_authToken;
    Log("Auth_CopyUserAuthToken -> synthetic");
    return kOk;
}

static void SxAuthTokenRelease(AuthToken*) {}

static uint32_t SxUserInfoCopy(void*, const CopyUserInfoOptions* options, UserInfo** out) {
    if (!out) return kNotFound;
    g_userInfo.userId = (options && options->targetUserId) ? options->targetUserId : EpicId();
    *out = &g_userInfo;
    Log("UserInfo_CopyUserInfo -> Player");
    return kOk;
}

static void SxUserInfoRelease(UserInfo*) {}

static int32_t SxFriendCount(void*, const void*) { Log("Friends_GetFriendCount -> 0"); return 0; }

static uint32_t SxAuthQueryIdToken(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
    return kOk;
}

static void* SxConnectLogin(void* handle, const void*, void* clientData, void (*done)(const void*)) {
    Log("Connect_Login -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, Puid()); });
    return handle;
}

static int32_t SxConnectUserCount(void*) { Log("Connect_GetLoggedInUsersCount -> 1"); return 1; }
static const char* SxConnectUserByIndex(void*, int32_t index) { Log("Connect_GetLoggedInUserByIndex -> %d", index); return index == 0 ? Puid() : nullptr; }

static uint32_t SxConnectMapping(void*, const char*, const char** out) {
    Log("Connect_GetProductUserIdMapping -> PUID");
    if (out) *out = Puid();
    return kOk;
}

static uint32_t SxConnectQueryMappings(void*, const void*, void* clientData, void (*done)(const void*)) {
    Log("Connect_QueryProductUserIdMappings -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk));
    return kOk;
}

static uint32_t SxConnectQueryExternal(void*, const void*, void* clientData, void (*done)(const void*)) {
    Log("Connect_QueryExternalAccountMappings -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk));
    return kOk;
}

static uint32_t SxConnectCreateDeviceId(void*, const void*, void* clientData, void (*done)(const void*)) {
    Log("Connect_CreateDeviceId -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk));
    return kOk;
}

static uint32_t SxConnectCreateUser(void*, const void*, void* clientData, void (*done)(const void*)) {
    Log("Connect_CreateUser -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, Puid()); });
    return kOk;
}

static uint32_t SxConnectLinkAccount(void*, const void*, void* clientData, void (*done)(const void*)) {
    Log("Connect_LinkAccount -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk));
    return kOk;
}

static uint32_t SxConnectCopyIdToken(void*, const void*, ConnectIdToken** out) {
    if (!out) return kNotFound;
    g_connectToken.productUserId = Puid();
    *out = &g_connectToken;
    Log("Connect_CopyIdToken -> synthetic len=%zu", std::strlen(kJwt));
    return kOk;
}

static void SxConnectIdTokenRelease(ConnectIdToken*) {}

static uint32_t SxConnectExternalMapping(void*, const void*, const char** out) {
    Log("Connect_GetExternalAccountMapping -> PUID");
    if (out) *out = Puid();
    return kOk;
}

static void* SxLobbyCreate(void* handle, const void*, void* clientData, void (*done)(const void*)) {
    Log("Lobby_CreateLobby -> %s", LobbyId());
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, LobbyId()); });
    return handle;
}

static void* SxLobbyJoin(void* handle, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, LobbyId()); });
    return handle;
}

static void SxLobbyLeave(void*, const void*, void* clientData, void (*done)(const void*)) { Defer(done, clientData, static_cast<int32_t>(kOk)); }
static void SxLobbyUpdate(void*, const void*, void* clientData, void (*done)(const void*)) { Defer(done, clientData, static_cast<int32_t>(kOk)); }
static void SxLobbyDestroy(void*, const void*, void* clientData, void (*done)(const void*)) { Defer(done, clientData, static_cast<int32_t>(kOk)); }

static uint32_t SxLobbyInviteCount(void*, const void*) { return 0; }

static uint32_t SxLobbyDetails(void*, const void*, void** out) {
    if (out) *out = nullptr;
    return kNotFound;
}

static void* SxSessionsCreateMod(void*, const void*) { return g_sessionMod; }

static void SxSessionsUpdate(void*, const void*, void* clientData, void (*done)(const void*)) {
    Log("Sessions_UpdateSession -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, SessionName()); });
}

static void SxSessionsStart(void*, const void*, void* clientData, void (*done)(const void*)) { Defer(done, clientData, static_cast<int32_t>(kOk)); }
static void SxSessionsEnd(void*, const void*, void* clientData, void (*done)(const void*)) { Defer(done, clientData, static_cast<int32_t>(kOk)); }
static void SxSessionsDestroy(void*, const void*, void* clientData, void (*done)(const void*)) { Defer(done, clientData, static_cast<int32_t>(kOk)); }

static uint32_t SxSessionsInviteCount(void*, const void*) { return 0; }

// Anti-cheat traffic rides on EOS P2P. These used to be no-op successes, which
// silently swallowed every frame the game tried to hand the server.
static uint32_t SxP2PSend(void* h, const void* o, const void*) {
    auto f = Fwd<uint32_t (*)(void*, const void*)>("EOS_P2P_SendPacket");
    const uint32_t r = f ? f(h, o) : kOk;
    Log("P2P_SendPacket -> %u", r);
    return r;
}

static uint32_t SxP2PSize(void* h, const void* o, uint32_t* outSize) {
    auto f = Fwd<uint32_t (*)(void*, const void*, uint32_t*)>("EOS_P2P_GetNextReceivedPacketSize");
    const uint32_t r = f ? f(h, o, outSize) : kNotFound;
    if (r != kOk && outSize) *outSize = 0;
    if (r == kOk && outSize && *outSize) Log("P2P_NextPacketSize -> %u", *outSize);
    return r;
}

static uint32_t SxP2PReceive(void* h, const void* o, void* peer, void* socket, void* channel, void* data, uint32_t* written) {
    auto f = Fwd<uint32_t (*)(void*, const void*, void*, void*, void*, void*, uint32_t*)>("EOS_P2P_ReceivePacket");
    const uint32_t r = f ? f(h, o, peer, socket, channel, data, written) : kNotFound;
    if (r == kOk) Log("P2P_ReceivePacket -> ok %u bytes", written ? *written : 0);
    return r;
}

static uint32_t SxP2PAccept(void* h, const void* o) {
    auto f = Fwd<uint32_t (*)(void*, const void*)>("EOS_P2P_AcceptConnection");
    const uint32_t r = f ? f(h, o) : kOk;
    Log("P2P_AcceptConnection -> %u", r);
    return r;
}

static uint32_t SxP2PClose(void* h, const void* o) {
    auto f = Fwd<uint32_t (*)(void*, const void*)>("EOS_P2P_CloseConnection");
    return f ? f(h, o) : kOk;
}

// ---- anti-cheat: forwarded wholesale to the real SDK -----------------------
template <typename T> static T AcFwd(const char* n) { return reinterpret_cast<T>(g_orig && g_realAc ? ::GetProcAddress(g_orig, n) : nullptr); }

// g_forwardAc / g_realAc are declared above SxGetAntiCheat
static void*         g_msgClientData = nullptr;
static void (*g_msgToServer)(const void*) = nullptr;
static unsigned char g_acPayload[256] = { 0x01 };
static uint32_t      g_acPayloadLen = 1;
static uint32_t      g_acIntervalMs = 5000;
static volatile LONG g_acWorker = 0;
static unsigned char g_lastChallenge[64];
static volatile LONG g_lastChallengeLen = 0;
static volatile LONG g_acChallengePending = 0;

static void AcLoadPayload() {
    wchar_t iv[32] = L"";
    if (::GetEnvironmentVariableW(L"SX_ACINTERVAL", iv, 32) > 0) {
        unsigned long v = ::wcstoul(iv, nullptr, 0);
        if (v >= 100) g_acIntervalMs = static_cast<uint32_t>(v);
    }
}

static int  g_acCrcMode = 0;
static int  g_acOpcode = 3;
static long g_acCrcPoly = 0x82F63B78L;

static void AcCrcInit() {
    int mode = -1, op = -1;
    wchar_t path[MAX_PATH] = L"";
    const DWORD n = ::GetEnvironmentVariableW(L"LOCALAPPDATA", path, MAX_PATH);
    if (n > 0 && n + 32 < MAX_PATH) {
        ::wcscat_s(path, L"\\SingularityX\\ac.txt");
        HANDLE f = ::CreateFileW(path, GENERIC_READ, FILE_SHARE_READ, nullptr, OPEN_EXISTING, 0, nullptr);
        if (f != INVALID_HANDLE_VALUE) {
            char b[32] = {};
            DWORD got = 0;
            if (::ReadFile(f, b, sizeof(b) - 1, &got, nullptr) && got) ::sscanf_s(b, "%d %d", &mode, &op);
            ::CloseHandle(f);
        }
    }
    wchar_t v[16] = L"";
    if (::GetEnvironmentVariableW(L"SX_ACCRC", v, 16) > 0) mode = static_cast<int>(::wcstol(v, nullptr, 0));
    if (mode >= 0 && mode <= 2) g_acCrcMode = mode;
    if (op >= 0 && op <= 255) g_acOpcode = op;
    g_acCrcPoly = (g_acCrcMode == 1) ? 0xEDB88320L : 0x82F63B78L;
    Log("AC crc mode %d opcode %d poly %08lX", g_acCrcMode, g_acOpcode, g_acCrcPoly);
}
static uint32_t SxAcCrc(const unsigned char* p, uint32_t n) {
    static uint32_t table[256];
    static long builtPoly = 0;
    if (builtPoly != g_acCrcPoly) {
        for (uint32_t i = 0; i < 256; ++i) {
            uint32_t c = i;
            for (int k = 0; k < 8; ++k) c = (c & 1) ? (static_cast<uint32_t>(g_acCrcPoly) ^ (c >> 1)) : (c >> 1);
            table[i] = c;
        }
        builtPoly = g_acCrcPoly;
    }
    uint32_t crc = 0xFFFFFFFFu;
    for (uint32_t i = 0; i < n; ++i) crc = table[(crc ^ p[i]) & 0xFF] ^ (crc >> 8);
    return crc ^ 0xFFFFFFFFu;
}

static void AcPost(const unsigned char* buf, uint32_t n) {
    if (!g_msgToServer || !n) return;
    struct Info { void* clientData; const void* data; uint32_t size; } info;
    info.clientData = g_msgClientData;
    info.data = buf;
    info.size = n;
    g_msgToServer(&info);
    Log("AC -> server %u bytes", n);
}

// The server repeats its challenge until the reply lands, so answer at once.
// No bare keepalive: an unparseable 1-byte frame next to a valid one only
// gives the server something to choke on.
// Called from ReceiveMessageFromServer the moment a frame lands: echo it back
// with the response opcode, leaving every other byte exactly as the server
// wrote it unless a CRC mode is selected.
static void AcReply(const void* data, uint32_t size) {
    if (!data || size < 8 || size > 64) return;
    unsigned char buf[64];
    std::memcpy(buf, data, size);
    buf[0] = static_cast<unsigned char>(g_acOpcode);
    if (g_acCrcMode != 2) {
        const uint32_t crc = SxAcCrc(buf, size - 4);
        std::memcpy(buf + size - 4, &crc, 4);
    }
    AcPost(buf, size);
}
static DWORD WINAPI AcWorker(LPVOID) {
    while (::InterlockedCompareExchange(&g_acWorker, 1, 1) == 1) {
        ::Sleep(20);
        if (::InterlockedCompareExchange(&g_acWorker, 1, 1) != 1) break;
        if (::InterlockedExchange(&g_acChallengePending, 0) != 1) continue;
        unsigned char buf[64];
        uint32_t n = static_cast<uint32_t>(g_lastChallengeLen);
        if (n > sizeof(buf)) n = sizeof(buf);
        std::memcpy(buf, g_lastChallenge, n);
        if (n >= 8) {
            buf[0] = static_cast<unsigned char>(g_acOpcode);
            if (g_acCrcMode != 2) {
                const uint32_t crc = SxAcCrc(buf, n - 4);
                std::memcpy(buf + n - 4, &crc, 4);
            }
        }
        AcPost(buf, n);
    }
    return 0;
}
static void AcStart() { if (::InterlockedCompareExchange(&g_acWorker, 1, 0) == 0) ::CreateThread(nullptr, 0, &AcWorker, nullptr, 0, nullptr); }
static void AcStop()  { ::InterlockedExchange(&g_acWorker, 0); }

static void (*g_realToServer)(const void*) = nullptr;

// Callback info is { clientData; data; size }.
static void ToServerTap(const void* raw) {
    struct Info { void* clientData; const void* data; uint32_t size; };
    const Info* i = static_cast<const Info*>(raw);
    if (i && i->data && i->size) LogHex("  TO_SERVER:", i->data, i->size);
    if (g_realToServer) g_realToServer(raw);
}
static uint64_t SxAcAddMsgToServer(void* h, const void* o, void* cd, void (*cb)(const void*)) {
    g_msgClientData = cd; g_msgToServer = cb; g_realToServer = cb;
    auto f = AcFwd<uint64_t (*)(void*, const void*, void*, void (*)(const void*))>("EOS_AntiCheatClient_AddNotifyMessageToServer");
    uint64_t r = f ? f(h, o, cd, &ToServerTap) : static_cast<uint64_t>(++g_notifyId);
    Log("AntiCheatClient_AddNotifyMessageToServer -> %llu", r); return r;
}
static void SxAcRemoveMsgToServer(void* h, uint64_t id) {
    auto f = AcFwd<void (*)(void*, uint64_t)>("EOS_AntiCheatClient_RemoveNotifyMessageToServer");
    if (f) f(h, id); Log("AntiCheatClient_RemoveNotifyMessageToServer(%llu)", id);
}
static uint64_t SxAcAddMsgToPeer(void* h, const void* o, void* cd, void (*cb)(const void*)) {
    auto f = AcFwd<uint64_t (*)(void*, const void*, void*, void (*)(const void*))>("EOS_AntiCheatClient_AddNotifyMessageToPeer");
    uint64_t r = f ? f(h, o, cd, &ToServerTap) : static_cast<uint64_t>(++g_notifyId);
    Log("AntiCheatClient_AddNotifyMessageToPeer -> %llu", r); return r;
}
static void SxAcRemoveMsgToPeer(void* h, uint64_t id) {
    auto f = AcFwd<void (*)(void*, uint64_t)>("EOS_AntiCheatClient_RemoveNotifyMessageToPeer");
    if (f) f(h, id);
}
static uint64_t SxAcAddPeerAction(void* h, const void* o, void* cd, void (*cb)(const void*)) {
    auto f = AcFwd<uint64_t (*)(void*, const void*, void*, void (*)(const void*))>("EOS_AntiCheatClient_AddNotifyPeerActionRequired");
    uint64_t r = f ? f(h, o, cd, &ToServerTap) : static_cast<uint64_t>(++g_notifyId);
    Log("AntiCheatClient_AddNotifyPeerActionRequired -> %llu", r); return r;
}
static void SxAcRemovePeerAction(void* h, uint64_t id) {
    auto f = AcFwd<void (*)(void*, uint64_t)>("EOS_AntiCheatClient_RemoveNotifyPeerActionRequired");
    if (f) f(h, id);
}
static uint64_t SxAcAddPeerAuth(void* h, const void* o, void* cd, void (*cb)(const void*)) {
    auto f = AcFwd<uint64_t (*)(void*, const void*, void*, void (*)(const void*))>("EOS_AntiCheatClient_AddNotifyPeerAuthStatusChanged");
    uint64_t r = f ? f(h, o, cd, &ToServerTap) : static_cast<uint64_t>(++g_notifyId);
    Log("AntiCheatClient_AddNotifyPeerAuthStatusChanged -> %llu", r); return r;
}
static void SxAcRemovePeerAuth(void* h, uint64_t id) {
    auto f = AcFwd<void (*)(void*, uint64_t)>("EOS_AntiCheatClient_RemoveNotifyPeerAuthStatusChanged");
    if (f) f(h, id);
}
static uint64_t SxAcAddIntegrity(void* h, const void* o, void* cd, void (*cb)(const void*)) {
    auto f = AcFwd<uint64_t (*)(void*, const void*, void*, void (*)(const void*))>("EOS_AntiCheatClient_AddNotifyClientIntegrityViolated");
    uint64_t r = f ? f(h, o, cd, &ToServerTap) : static_cast<uint64_t>(++g_notifyId);
    Log("AntiCheatClient_AddNotifyClientIntegrityViolated -> %llu", r); return r;
}
static void SxAcRemoveIntegrity(void* h, uint64_t id) {
    auto f = AcFwd<void (*)(void*, uint64_t)>("EOS_AntiCheatClient_RemoveNotifyClientIntegrityViolated");
    if (f) f(h, id);
}
static uint32_t SxAcSystemConfig(void* h, const void* o, void* out) {
    auto f = AcFwd<uint32_t (*)(void*, const void*, void*)>("EOS_AntiCheatClient_GetSystemConfig");
    if (f) { uint32_t r = f(h, o, out); Log("AntiCheatClient_GetSystemConfig -> %u", r); return r; }
    if (out) *static_cast<int32_t*>(out) = 0x3F;
    Log("AntiCheatClient_GetSystemConfig -> faked 0x3F");
    return kOk;
}
static uint32_t SxAcRequirementStatus(void* h, const void* o, void* out) {
    auto f = AcFwd<uint32_t (*)(void*, const void*, void*)>("EOS_AntiCheatClient_GetSystemRequirementStatus");
    uint32_t r = f ? f(h, o, out) : kOk;
    Log("AntiCheatClient_GetSystemRequirementStatus -> %u", r); return r;
}
static uint32_t SxAcGetSetting(void* h, const void* o, void* out) {
    auto f = AcFwd<uint32_t (*)(void*, const void*, void*)>("EOS_AntiCheatClient_GetPersistentSetting");
    uint32_t r = f ? f(h, o, out) : kOk; return r;
}
static uint32_t SxAcSetSetting(void* h, const void* o) {
    auto f = AcFwd<uint32_t (*)(void*, const void*)>("EOS_AntiCheatClient_SetPersistentSetting");
    return f ? f(h, o) : kOk;
}
static uint32_t SxAcReserved02(void* h, const void* a, const void* b) {
    auto f = AcFwd<uint32_t (*)(void*, const void*, const void*)>("EOS_AntiCheatClient_Reserved02");
    return f ? f(h, a, b) : kOk;
}
static uint32_t SxAcBegin(void* h, const void* o) {
    g_attested = true;
    auto f = AcFwd<uint32_t (*)(void*, const void*)>("EOS_AntiCheatClient_BeginSession");
    const uint32_t real = f ? f(h, o) : kOk;
    Log("AntiCheatClient_BeginSession real -> %u (reporting %u)", real, kOk);
    AcLoadPayload();
    AcCrcInit();
    AcStart();
    return kOk;
}static uint32_t SxAcEnd(void* h, const void* o) {
    g_attested = false; AcStop();
    auto f = AcFwd<uint32_t (*)(void*, const void*)>("EOS_AntiCheatClient_EndSession");
    uint32_t r = f ? f(h, o) : kOk;
    Log("AntiCheatClient_EndSession -> %u", r); return r;
}
static uint32_t SxAcPoll(void* h, const void* o, void* st) {
    auto f = AcFwd<uint32_t (*)(void*, const void*, void*)>("EOS_AntiCheatClient_PollStatus");
    return f ? f(h, o, st) : kOk;
}
static uint32_t SxAcBuildId(void* h, const void* o, uint32_t* out) {
    auto f = AcFwd<uint32_t (*)(void*, const void*, uint32_t*)>("EOS_AntiCheatClient_GetModuleBuildId");
    if (f) { uint32_t r = f(h, o, out); Log("GetModuleBuildId -> %u", out ? *out : 0); return r; }
    if (out) *out = 0;
    Log("GetModuleBuildId -> faked 0");
    return kOk;
}
// The real client answers NotAuthorized because it has no driver and no
// authenticated peer, so its protection is unusable. Copy plaintext through;
// the server's own frames are plaintext too.
struct SxAcMsgOpts {
    int32_t     apiVersion;
    int32_t     pad0;
    void*       localUserId;
    uint32_t    dataLength;
    uint32_t    pad1;
    const void* data;
    uint32_t    outBufferSize;
};

static uint32_t SxAcProtectLen(void* h, const void* o, uint32_t* out) {
    (void)h;
    const SxAcMsgOpts* p = static_cast<const SxAcMsgOpts*>(o);
    const uint32_t in = p ? p->dataLength : 0;
    if (out) *out = in + 16;
    Log("ProtectMessageOutputLength(%u) -> %u", in, in + 16);
    return kOk;
}

static uint32_t SxAcProtect(void* h, const void* o, void* buf, uint32_t* len) {
    (void)h;
    const SxAcMsgOpts* p = static_cast<const SxAcMsgOpts*>(o);
    if (!p || !buf || !len) { Log("ProtectMessage -> bad args"); return kOk; }
    const uint32_t in = p->dataLength;
    if (in && p->data) std::memcpy(buf, p->data, in);
    *len = in;
    Log("ProtectMessage(%u) -> %u passthrough", in, in);
    return kOk;
}

static uint32_t SxAcUnprotect(void* h, const void* o, void* buf, uint32_t* len, uint32_t res) {
    (void)h; (void)res;
    const SxAcMsgOpts* p = static_cast<const SxAcMsgOpts*>(o);
    if (!p || !buf || !len) return kOk;
    const uint32_t in = p->dataLength;
    if (in && p->data) std::memcpy(buf, p->data, in);
    *len = in;
    Log("UnprotectMessage(%u) -> %u passthrough", in, in);
    return kOk;
}
static uint32_t SxAcFromServer(void* h, const void* o) {
    if (o) {
        const unsigned char* b = static_cast<const unsigned char*>(o);
        uint32_t size = 0; const void* data = nullptr;
        std::memcpy(&size, b + 4, 4);
        std::memcpy(&data, b + 8, sizeof(data));
        if (data && size) { LogHex("  FROM_SERVER:", data, size); AcReply(data, size); }
    }
    auto f = AcFwd<uint32_t (*)(void*, const void*)>("EOS_AntiCheatClient_ReceiveMessageFromServer");
    if (f) return f(h, o);
    if (o) {
        const unsigned char* b = static_cast<const unsigned char*>(o);
        uint32_t size = 0; const void* data = nullptr;
        std::memcpy(&size, b + 4, 4);
        std::memcpy(&data, b + 8, sizeof(data));
        if (data && size && size <= sizeof(g_lastChallenge)) {
            std::memcpy(g_lastChallenge, data, size);
            g_lastChallengeLen = static_cast<LONG>(size);
            LogHex("  payload:", data, size);
        }
    }
    return kOk;
}
static uint32_t SxAcFromPeer(void* h, const void* o) {
    auto f = AcFwd<uint32_t (*)(void*, const void*)>("EOS_AntiCheatClient_ReceiveMessageFromPeer");
    return f ? f(h, o) : kOk;
}
static uint32_t SxAcRegisterPeer(void* h, const void* o) {
    auto f = AcFwd<uint32_t (*)(void*, const void*)>("EOS_AntiCheatClient_RegisterPeer");
    uint32_t r = f ? f(h, o) : kOk; Log("RegisterPeer -> %u", r); return r;
}
static uint32_t SxAcUnregisterPeer(void* h, const void* o) {
    auto f = AcFwd<uint32_t (*)(void*, const void*)>("EOS_AntiCheatClient_UnregisterPeer");
    return f ? f(h, o) : kOk;
}
static uint32_t SxAcCatalog(void* h, const void* o) {
    auto f = AcFwd<uint32_t (*)(void*, const void*)>("EOS_AntiCheatClient_AddExternalIntegrityCatalog");
    return f ? f(h, o) : kOk;
}

// ===== slot wiring ===========================================================

void ResolveAll(HMODULE self) {
    wchar_t own[MAX_PATH] = L"";
    if (!::GetModuleFileNameW(self, own, MAX_PATH)) return;
    wchar_t* slash = wcsrchr(own, L'\\');
    if (!slash) return;
    *slash = L'\0';
    wchar_t orig[MAX_PATH] = L"";
    if (::swprintf_s(orig, MAX_PATH, L"%s\\EOSSDK-Win64-Shipping_orig.dll", own) <= 0) return;
    g_orig = ::LoadLibraryW(orig);
    if (!g_orig) { Log("!! original SDK missing at %ls - every thunk will fault", orig); return; }

    g_userInfo.displayName = DisplayName();

    for (unsigned i = 0; i < kForwardCount; ++i) g_slots[i] = ::GetProcAddress(g_orig, kForwardNames[i]);

    struct Override { const char* name; FARPROC fn; };
    const Override kOverrides[] = {
        {"EOS_Initialize", reinterpret_cast<FARPROC>(&SxInitialize)},
        {"EOS_Shutdown", reinterpret_cast<FARPROC>(&SxShutdown)},
        {"EOS_GetVersion", reinterpret_cast<FARPROC>(&SxGetVersion)},
        {"EOS_Mercury_Initialize", reinterpret_cast<FARPROC>(&SxMercuryInit)},
        {"EOS_Platform_Tick", reinterpret_cast<FARPROC>(&SxPlatformTick)},
        {"EOS_Platform_GetAuthInterface", reinterpret_cast<FARPROC>(&SxGetAuth)},
        {"EOS_Platform_GetConnectInterface", reinterpret_cast<FARPROC>(&SxGetConnect)},
        {"EOS_Platform_GetLobbyInterface", reinterpret_cast<FARPROC>(&SxGetLobby)},
        {"EOS_Platform_GetSessionsInterface", reinterpret_cast<FARPROC>(&SxGetSessions)},
        {"EOS_Platform_GetP2PInterface", reinterpret_cast<FARPROC>(&SxGetP2P)},
        {"EOS_Platform_GetAntiCheatClientInterface", reinterpret_cast<FARPROC>(&SxGetAntiCheat)},
        {"EOS_Platform_Create", reinterpret_cast<FARPROC>(&SxPlatformCreate)},
        {"EOS_Platform_Release", reinterpret_cast<FARPROC>(&SxPlatformRelease)},
        {"EOS_ProductUserId_IsValid", reinterpret_cast<FARPROC>(&SxPuidValid)},
        {"EOS_EpicAccountId_IsValid", reinterpret_cast<FARPROC>(&SxEpicValid)},
        {"EOS_Auth_Login", reinterpret_cast<FARPROC>(&SxAuthLogin)},
        {"EOS_Auth_Logout", reinterpret_cast<FARPROC>(&SxAuthLogout)},
        {"EOS_Auth_GetLoggedInAccountsCount", reinterpret_cast<FARPROC>(&SxAuthAccountCount)},
        {"EOS_Auth_GetLoggedInAccountByIndex", reinterpret_cast<FARPROC>(&SxAuthAccountByIndex)},
        {"EOS_Auth_GetSelectedAccountId", reinterpret_cast<FARPROC>(&SxAuthSelectedAccount)},
        {"EOS_Auth_CopyIdToken", reinterpret_cast<FARPROC>(&SxAuthCopyIdToken)},
        {"EOS_Auth_IdToken_Release", reinterpret_cast<FARPROC>(&SxAuthIdTokenRelease)},
        {"EOS_Auth_CopyUserAuthToken", reinterpret_cast<FARPROC>(&SxAuthCopyToken)},
        {"EOS_Auth_Token_Release", reinterpret_cast<FARPROC>(&SxAuthTokenRelease)},
        {"EOS_UserInfo_CopyUserInfo", reinterpret_cast<FARPROC>(&SxUserInfoCopy)},
        {"EOS_UserInfo_Release", reinterpret_cast<FARPROC>(&SxUserInfoRelease)},
        {"EOS_Friends_GetFriendCount", reinterpret_cast<FARPROC>(&SxFriendCount)},
        {"EOS_Auth_QueryIdToken", reinterpret_cast<FARPROC>(&SxAuthQueryIdToken)},
        {"EOS_Connect_Login", reinterpret_cast<FARPROC>(&SxConnectLogin)},
        {"EOS_Connect_GetLoggedInUsersCount", reinterpret_cast<FARPROC>(&SxConnectUserCount)},
        {"EOS_Connect_GetLoggedInUserByIndex", reinterpret_cast<FARPROC>(&SxConnectUserByIndex)},
        {"EOS_Connect_GetProductUserIdMapping", reinterpret_cast<FARPROC>(&SxConnectMapping)},
        {"EOS_Connect_QueryProductUserIdMappings", reinterpret_cast<FARPROC>(&SxConnectQueryMappings)},
        {"EOS_Connect_QueryExternalAccountMappings", reinterpret_cast<FARPROC>(&SxConnectQueryExternal)},
        {"EOS_Connect_CreateDeviceId", reinterpret_cast<FARPROC>(&SxConnectCreateDeviceId)},
        {"EOS_Connect_CreateUser", reinterpret_cast<FARPROC>(&SxConnectCreateUser)},
        {"EOS_Connect_LinkAccount", reinterpret_cast<FARPROC>(&SxConnectLinkAccount)},
        {"EOS_Connect_CopyIdToken", reinterpret_cast<FARPROC>(&SxConnectCopyIdToken)},
        {"EOS_Connect_IdToken_Release", reinterpret_cast<FARPROC>(&SxConnectIdTokenRelease)},
        {"EOS_Connect_GetExternalAccountMapping", reinterpret_cast<FARPROC>(&SxConnectExternalMapping)},
        {"EOS_Lobby_CreateLobby", reinterpret_cast<FARPROC>(&SxLobbyCreate)},
        {"EOS_Lobby_JoinLobby", reinterpret_cast<FARPROC>(&SxLobbyJoin)},
        {"EOS_Lobby_LeaveLobby", reinterpret_cast<FARPROC>(&SxLobbyLeave)},
        {"EOS_Lobby_UpdateLobby", reinterpret_cast<FARPROC>(&SxLobbyUpdate)},
        {"EOS_Lobby_DestroyLobby", reinterpret_cast<FARPROC>(&SxLobbyDestroy)},
        {"EOS_Lobby_GetInviteCount", reinterpret_cast<FARPROC>(&SxLobbyInviteCount)},
        {"EOS_Lobby_CopyLobbyDetailsHandle", reinterpret_cast<FARPROC>(&SxLobbyDetails)},
        {"EOS_Sessions_CreateSessionModification", reinterpret_cast<FARPROC>(&SxSessionsCreateMod)},
        {"EOS_Sessions_UpdateSession", reinterpret_cast<FARPROC>(&SxSessionsUpdate)},
        {"EOS_Sessions_StartSession", reinterpret_cast<FARPROC>(&SxSessionsStart)},
        {"EOS_Sessions_EndSession", reinterpret_cast<FARPROC>(&SxSessionsEnd)},
        {"EOS_Sessions_DestroySession", reinterpret_cast<FARPROC>(&SxSessionsDestroy)},
        {"EOS_Sessions_GetInviteCount", reinterpret_cast<FARPROC>(&SxSessionsInviteCount)},
        {"EOS_P2P_SendPacket", reinterpret_cast<FARPROC>(&SxP2PSend)},
        {"EOS_P2P_GetNextReceivedPacketSize", reinterpret_cast<FARPROC>(&SxP2PSize)},
        {"EOS_P2P_ReceivePacket", reinterpret_cast<FARPROC>(&SxP2PReceive)},
        {"EOS_P2P_AcceptConnection", reinterpret_cast<FARPROC>(&SxP2PAccept)},
        {"EOS_P2P_CloseConnection", reinterpret_cast<FARPROC>(&SxP2PClose)},
        {"EOS_AntiCheatClient_AddNotifyMessageToServer", reinterpret_cast<FARPROC>(&SxAcAddMsgToServer)},
        {"EOS_AntiCheatClient_RemoveNotifyMessageToServer", reinterpret_cast<FARPROC>(&SxAcRemoveMsgToServer)},
        {"EOS_AntiCheatClient_AddNotifyMessageToPeer", reinterpret_cast<FARPROC>(&SxAcAddMsgToPeer)},
        {"EOS_AntiCheatClient_RemoveNotifyMessageToPeer", reinterpret_cast<FARPROC>(&SxAcRemoveMsgToPeer)},
        {"EOS_AntiCheatClient_AddNotifyPeerActionRequired", reinterpret_cast<FARPROC>(&SxAcAddPeerAction)},
        {"EOS_AntiCheatClient_RemoveNotifyPeerActionRequired", reinterpret_cast<FARPROC>(&SxAcRemovePeerAction)},
        {"EOS_AntiCheatClient_AddNotifyPeerAuthStatusChanged", reinterpret_cast<FARPROC>(&SxAcAddPeerAuth)},
        {"EOS_AntiCheatClient_RemoveNotifyPeerAuthStatusChanged", reinterpret_cast<FARPROC>(&SxAcRemovePeerAuth)},
        {"EOS_AntiCheatClient_AddNotifyClientIntegrityViolated", reinterpret_cast<FARPROC>(&SxAcAddIntegrity)},
        {"EOS_AntiCheatClient_RemoveNotifyClientIntegrityViolated", reinterpret_cast<FARPROC>(&SxAcRemoveIntegrity)},
        {"EOS_AntiCheatClient_GetSystemConfig", reinterpret_cast<FARPROC>(&SxAcSystemConfig)},
        {"EOS_AntiCheatClient_GetSystemRequirementStatus", reinterpret_cast<FARPROC>(&SxAcRequirementStatus)},
        {"EOS_AntiCheatClient_GetPersistentSetting", reinterpret_cast<FARPROC>(&SxAcGetSetting)},
        {"EOS_AntiCheatClient_SetPersistentSetting", reinterpret_cast<FARPROC>(&SxAcSetSetting)},
        {"EOS_AntiCheatClient_Reserved02", reinterpret_cast<FARPROC>(&SxAcReserved02)},
        {"EOS_AntiCheatClient_BeginSession", reinterpret_cast<FARPROC>(&SxAcBegin)},
        {"EOS_AntiCheatClient_EndSession", reinterpret_cast<FARPROC>(&SxAcEnd)},
        {"EOS_AntiCheatClient_PollStatus", reinterpret_cast<FARPROC>(&SxAcPoll)},
        {"EOS_AntiCheatClient_GetModuleBuildId", reinterpret_cast<FARPROC>(&SxAcBuildId)},
        {"EOS_AntiCheatClient_GetProtectMessageOutputLength", reinterpret_cast<FARPROC>(&SxAcProtectLen)},
        {"EOS_AntiCheatClient_ProtectMessage", reinterpret_cast<FARPROC>(&SxAcProtect)},
        {"EOS_AntiCheatClient_UnprotectMessage", reinterpret_cast<FARPROC>(&SxAcUnprotect)},
        {"EOS_AntiCheatClient_ReceiveMessageFromServer", reinterpret_cast<FARPROC>(&SxAcFromServer)},
        {"EOS_AntiCheatClient_ReceiveMessageFromPeer", reinterpret_cast<FARPROC>(&SxAcFromPeer)},
        {"EOS_AntiCheatClient_RegisterPeer", reinterpret_cast<FARPROC>(&SxAcRegisterPeer)},
        {"EOS_AntiCheatClient_UnregisterPeer", reinterpret_cast<FARPROC>(&SxAcUnregisterPeer)},
        {"EOS_AntiCheatClient_AddExternalIntegrityCatalog", reinterpret_cast<FARPROC>(&SxAcCatalog)},
    };

    for (const auto& entry : kOverrides) {
        bool found = false;
        for (unsigned i = 0; i < kForwardCount; ++i) {
            if (std::strcmp(kForwardNames[i], entry.name) == 0) {
                g_slots[i] = entry.fn;
                ++g_overridden;
                found = true;
                break;
            }
        }
        if (!found) Log("!! no slot for %s", entry.name);
    }
}

}  // namespace

// ---------------------------------------------------------------------------
// Names the .def exports directly, because genproxy.ps1 emits no thunk for them.
// Each wrapper is the real symbol the linker and the loader need; the body lives
// in the namespace above so slot wiring and direct dispatch share one copy.
// GetSystemConfig / GetSystemRequirementStatus / Get+SetPersistentSetting /
// Reserved02 are NOT here: they already have thunks.
// ---------------------------------------------------------------------------
extern "C" {

uint32_t EOS_AntiCheatClient_BeginSession(void* h, const BeginSessionOptions* options) {
    return SxAcBegin(h, options);
}

uint32_t EOS_AntiCheatClient_EndSession(void* h, const void* options) {
    return SxAcEnd(h, options);
}

uint32_t EOS_AntiCheatClient_PollStatus(void* h, const void* options, void* outStatus) {
    return SxAcPoll(h, options, outStatus);
}

uint32_t EOS_AntiCheatClient_GetModuleBuildId(void* h, const void* options, uint32_t* outId) {
    return SxAcBuildId(h, options, outId);
}

uint32_t EOS_AntiCheatClient_GetProtectMessageOutputLength(void* h, const void* options, uint32_t* outLength) {
    return SxAcProtectLen(h, options, outLength);
}

uint32_t EOS_AntiCheatClient_ProtectMessage(void* h, const MessageOptions* options, void* outBuffer, uint32_t* inOutLength) {
    return SxAcProtect(h, options, outBuffer, inOutLength);
}

uint32_t EOS_AntiCheatClient_UnprotectMessage(void* h, const UnprotectOptions* options, void* outBuffer, uint32_t* outLength, uint32_t reserved) {
    return SxAcUnprotect(h, options, outBuffer, outLength, reserved);
}

uint32_t EOS_AntiCheatClient_ReceiveMessageFromServer(void* h, const void* options) {
    return SxAcFromServer(h, options);
}

uint32_t EOS_AntiCheatClient_ReceiveMessageFromPeer(void* h, const void* options) {
    return SxAcFromPeer(h, options);
}

uint32_t EOS_AntiCheatClient_RegisterPeer(void* h, const void* options) {
    return SxAcRegisterPeer(h, options);
}

uint32_t EOS_AntiCheatClient_UnregisterPeer(void* h, const void* options) {
    return SxAcUnregisterPeer(h, options);
}

uint32_t EOS_AntiCheatClient_AddExternalIntegrityCatalog(void* h, const void* options) {
    return SxAcCatalog(h, options);
}

// Not in the 1.20 export set; harmless if resolved, so they stay.
uint64_t EOS_AntiCheatClient_AddNotifyConnectionAcceptance(void*, const void*, void*, void (*)(const void*)) {
    Log("AntiCheatClient_AddNotifyConnectionAcceptance -> %llu", ++g_notifyId);
    return g_notifyId;
}

void EOS_AntiCheatClient_RemoveNotifyConnectionAcceptance(void*, uint64_t id) {
    Log("AntiCheatClient_RemoveNotifyConnectionAcceptance(%llu)", id);
}

uint64_t EOS_AntiCheatClient_AddNotifyConnectionRequest(void*, const void*, void*, void (*)(const void*)) {
    Log("AntiCheatClient_AddNotifyConnectionRequest -> %llu", ++g_notifyId);
    return g_notifyId;
}

void EOS_AntiCheatClient_RemoveNotifyConnectionRequest(void*, uint64_t id) {
    Log("AntiCheatClient_RemoveNotifyConnectionRequest(%llu)", id);
}

BOOL WINAPI DllMain(HINSTANCE self, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) {
        ::DisableThreadLibraryCalls(self);
        InitLogPath();
        ResolveAll(self);
        Log("--- proxy attached (pid %lu, %u slots, %u overridden, orig=%p) ---",
            ::GetCurrentProcessId(), kForwardCount, g_overridden, g_orig);
        g_drainThread = ::CreateThread(nullptr, 0, DrainThread, nullptr, 0, nullptr);
    } else if (reason == DLL_PROCESS_DETACH) {
        g_stop = true;
        if (g_drainThread) {
            ::WaitForSingleObject(g_drainThread, 1000);
            ::CloseHandle(g_drainThread);
            g_drainThread = nullptr;
        }
    }
    return TRUE;
}

}  // extern "C"




// The stock SDK carries .eos and _RDATA sections; the in-game agent treats a
// module without them as an unknown build, so keep the section names present.
#pragma comment(linker, "/INCLUDE:sx_eos_marker")
#pragma comment(linker, "/INCLUDE:sx_rdata_marker")
extern "C" {
#pragma section(".eos", read)
__declspec(allocate(".eos")) unsigned char sx_eos_marker[16] = { 0 };
#pragma section("_RDATA", read)
__declspec(allocate("_RDATA")) unsigned char sx_rdata_marker[8] = { 0 };
}
