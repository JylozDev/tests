// EOS proxy - phases 2/3: auth/connect/lobby/session/P2P emulation.
// Loaded in place of EOSSDK-Win64-Shipping.dll. Everything forwards to the
// real SDK (*_orig.dll) except the surface below, which answers from synthetic
// state so init never reaches Epic and never blocks on a login.
//
// Completions are QUEUED and drained on EOS_Platform_Tick. EOS never invokes a
// completion inline; a synchronous Success with no callback hangs the caller.
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>

#include <cstdarg>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <functional>
#include <mutex>
#include <vector>

namespace {

constexpr uint32_t kOk = 0;
constexpr uint32_t kNotFound = 6;
constexpr int32_t kApiVersion = 1;

#include "slots.inc"

HMODULE g_orig = nullptr;
FARPROC g_slots[kForwardCount > 0 ? kForwardCount : 1] = {};

SRWLOCK g_logLock = SRWLOCK_INIT;
wchar_t g_logPath[MAX_PATH] = L"";
uint32_t g_calls = 0;
bool g_attested = false;

template <typename T>
T Fwd(const char* name) {
    if (!g_orig) return nullptr;
    return reinterpret_cast<T>(::GetProcAddress(g_orig, name));
}

// Opaque ids must stay valid for the platform lifetime: static storage.
const char* EpicId() { static const char k[] = "0002a1b2c3d4e5f6a7b8c9d0e1f2a3b4"; return k; }
const char* Puid() { static const char k[] = "0002b1c2d3e4f5a6b7c8d9e0f1a2b3c4"; return k; }
const char* LobbyId() { static const char k[] = "0002c1d2e3f4a5b6c7d8e9f0a1b2c3d4"; return k; }
const char* SessionName() { static const char k[] = "singularityx"; return k; }

struct Pending {
    void (*fn)(const void*);
    std::vector<uint8_t> info;
};

std::mutex g_queueLock;
std::vector<Pending> g_queue;

void Defer(void (*fn)(const void*), void* clientData, int32_t result,
           const std::function<void(uint8_t*)>& fill = nullptr) {
    if (!fn) return;
    Pending p;
    p.fn = fn;
    p.info.assign(256, 0);
    std::memcpy(p.info.data(), &result, sizeof(result));
    std::memcpy(p.info.data() + 8, &clientData, sizeof(clientData));
    if (fill) fill(p.info.data());
    std::lock_guard<std::mutex> lock(g_queueLock);
    g_queue.push_back(std::move(p));
}

void Drain() {
    std::vector<Pending> batch;
    {
        std::lock_guard<std::mutex> lock(g_queueLock);
        batch.swap(g_queue);
    }
    for (auto& p : batch) p.fn(p.info.data());
}

void ResolveAll() {
    wchar_t own[MAX_PATH] = L"";
    if (!::GetModuleFileNameW(::GetModuleHandleW(L"EOSSDK-Win64-Shipping.dll"), own, MAX_PATH)) return;
    wchar_t* slash = wcsrchr(own, L'\\');
    if (!slash) return;
    *slash = L'\0';
    wchar_t orig[MAX_PATH] = L"";
    if (::swprintf_s(orig, MAX_PATH, L"%s\\EOSSDK-Win64-Shipping_orig.dll", own) <= 0) return;
    g_orig = ::LoadLibraryW(orig);
    if (!g_orig) return;
    for (unsigned i = 0; i < kForwardCount; ++i) g_slots[i] = ::GetProcAddress(g_orig, kForwardNames[i]);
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

struct MessageOptions { int32_t apiVersion; const void* data; uint32_t dataLengthBytes; uint32_t outBufferLengthBytes; };
struct UnprotectOptions { int32_t apiVersion; const void* data; uint32_t dataLengthBytes; };
struct BeginSessionOptions { int32_t apiVersion; void* localUserId; int32_t mode; };
struct CopyIdTokenOptions { int32_t apiVersion; const char* accountId; };
struct IdToken { int32_t apiVersion; const char* accountId; const char* jsonWebToken; };

IdToken g_idToken{kApiVersion, nullptr, "eyJhbGciOiJIUzI1NiJ9.singularityx.attested"};
void* g_sessionMod = reinterpret_cast<void*>(static_cast<uintptr_t>(0x5158));

void FillId(uint8_t* buf, const char* id) { std::memcpy(buf + 16, &id, sizeof(id)); }

}  // namespace

extern "C" {

__declspec(dllexport) void EOS_Platform_Tick(void* handle) {
    Drain();
    auto fn = Fwd<void (*)(void*)>("EOS_Platform_Tick");
    if (fn) fn(handle);
}

__declspec(dllexport) void* EOS_Platform_GetAuthInterface(void* p) {
    auto fn = Fwd<void* (*)(void*)>("EOS_Platform_GetAuthInterface");
    return fn ? fn(p) : nullptr;
}

__declspec(dllexport) void* EOS_Platform_GetConnectInterface(void* p) {
    auto fn = Fwd<void* (*)(void*)>("EOS_Platform_GetConnectInterface");
    return fn ? fn(p) : nullptr;
}

__declspec(dllexport) void* EOS_Platform_GetLobbyInterface(void* p) {
    auto fn = Fwd<void* (*)(void*)>("EOS_Platform_GetLobbyInterface");
    return fn ? fn(p) : nullptr;
}

__declspec(dllexport) void* EOS_Platform_GetSessionsInterface(void* p) {
    auto fn = Fwd<void* (*)(void*)>("EOS_Platform_GetSessionsInterface");
    return fn ? fn(p) : nullptr;
}

__declspec(dllexport) void* EOS_Platform_GetP2PInterface(void* p) {
    auto fn = Fwd<void* (*)(void*)>("EOS_Platform_GetP2PInterface");
    return fn ? fn(p) : nullptr;
}

__declspec(dllexport) void* EOS_Auth_Login(void* handle, const void* options, void* clientData,
                                           void (*done)(const void*)) {
    const char* id = nullptr;
    if (options) std::memcpy(&id, static_cast<const uint8_t*>(options) + 16, sizeof(id));
    Log("Auth_Login id=%s -> Success", id ? id : "(null)");
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, EpicId()); });
    return handle;
}

__declspec(dllexport) void EOS_Auth_Logout(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
}

__declspec(dllexport) int32_t EOS_Auth_GetLoggedInAccountsCount(void*) { return 1; }

__declspec(dllexport) const char* EOS_Auth_GetLoggedInAccountByIndex(void*, int32_t index) {
    return index == 0 ? EpicId() : nullptr;
}

__declspec(dllexport) uint32_t EOS_Auth_GetSelectedAccountId(void*, const char* localUserId,
                                                             const char** outSelected) {
    if (outSelected) *outSelected = localUserId ? localUserId : EpicId();
    return kOk;
}

__declspec(dllexport) uint32_t EOS_Auth_CopyIdToken(void*, const CopyIdTokenOptions* options,
                                                    IdToken** outToken) {
    if (!outToken) return kNotFound;
    g_idToken.accountId = (options && options->accountId) ? options->accountId : EpicId();
    *outToken = &g_idToken;
    Log("Auth_CopyIdToken -> synthetic token");
    return kOk;
}

__declspec(dllexport) void EOS_Auth_IdToken_Release(IdToken*) {}

__declspec(dllexport) uint32_t EOS_Auth_QueryIdToken(void*, const void*, void* clientData,
                                                     void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
    return kOk;
}

__declspec(dllexport) void* EOS_Connect_Login(void* handle, const void*, void* clientData,
                                              void (*done)(const void*)) {
    Log("Connect_Login -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, Puid()); });
    return handle;
}

__declspec(dllexport) int32_t EOS_Connect_GetLoggedInUsersCount(void*) { return 1; }

__declspec(dllexport) const char* EOS_Connect_GetLoggedInUserByIndex(void*, int32_t index) {
    return index == 0 ? Puid() : nullptr;
}

__declspec(dllexport) uint32_t EOS_Connect_GetProductUserIdMapping(void*, const char*, const char** out) {
    if (out) *out = Puid();
    return kOk;
}

__declspec(dllexport) void* EOS_Lobby_CreateLobby(void* handle, const void*, void* clientData,
                                                  void (*done)(const void*)) {
    Log("Lobby_CreateLobby -> %s", LobbyId());
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, LobbyId()); });
    return handle;
}

__declspec(dllexport) void* EOS_Lobby_JoinLobby(void* handle, const void*, void* clientData,
                                                void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, LobbyId()); });
    return handle;
}

__declspec(dllexport) void EOS_Lobby_LeaveLobby(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
}

__declspec(dllexport) void EOS_Lobby_UpdateLobby(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
}

__declspec(dllexport) void EOS_Lobby_DestroyLobby(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
}

__declspec(dllexport) uint32_t EOS_Lobby_GetInviteCount(void*, const void*) { return 0; }

__declspec(dllexport) uint32_t EOS_Lobby_CopyLobbyDetailsHandle(void*, const void*, void** out) {
    if (out) *out = nullptr;
    return kNotFound;
}

__declspec(dllexport) void* EOS_Sessions_CreateSessionModification(void*, const void*) {
    return g_sessionMod;
}

__declspec(dllexport) void EOS_Sessions_UpdateSession(void*, const void*, void* clientData, void (*done)(const void*)) {
    Log("Sessions_UpdateSession -> Success");
    Defer(done, clientData, static_cast<int32_t>(kOk), [](uint8_t* b) { FillId(b, SessionName()); });
}

__declspec(dllexport) void EOS_Sessions_StartSession(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
}

__declspec(dllexport) void EOS_Sessions_EndSession(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
}

__declspec(dllexport) void EOS_Sessions_DestroySession(void*, const void*, void* clientData, void (*done)(const void*)) {
    Defer(done, clientData, static_cast<int32_t>(kOk));
}

__declspec(dllexport) uint32_t EOS_Sessions_GetInviteCount(void*, const void*) { return 0; }

__declspec(dllexport) uint32_t EOS_P2P_SendPacket(void*, const void*, const void*) { return kOk; }

__declspec(dllexport) uint32_t EOS_P2P_GetNextReceivedPacketSize(void*, const void*, uint32_t* outSize) {
    if (outSize) *outSize = 0;
    return kOk;
}

__declspec(dllexport) uint32_t EOS_P2P_ReceivePacket(void*, const void*, void*, void*, void*, void*, uint32_t* outSize) {
    if (outSize) *outSize = 0;
    return kNotFound;
}

__declspec(dllexport) uint32_t EOS_P2P_AcceptConnection(void*, const void*) { return kOk; }

__declspec(dllexport) uint32_t EOS_P2P_CloseConnection(void*, const void*) { return kOk; }

__declspec(dllexport) uint32_t EOS_AntiCheatClient_BeginSession(void*, const BeginSessionOptions* options) {
    g_attested = true;
    Log("AntiCheatClient_BeginSession mode=%d -> Success (attested)", options ? options->mode : -1);
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_EndSession(void*, const void*) {
    g_attested = false;
    Log("AntiCheatClient_EndSession -> Success");
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_PollStatus(void*, const void*, void* outStatus) {
    if (++g_calls % 240 == 1) Log("PollStatus #%u attested=%d", g_calls, g_attested ? 1 : 0);
    if (outStatus) std::memset(outStatus, 0, 32);
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_GetModuleBuildId(void*, char* outBuffer, uint32_t* inOutLength) {
    static const char kId[] = "singularityx+eac-emulation";
    const uint32_t have = inOutLength ? *inOutLength : 0;
    const uint32_t want = static_cast<uint32_t>(sizeof(kId) - 1);
    if (outBuffer && have) std::memcpy(outBuffer, kId, have < want ? have : want);
    if (inOutLength) *inOutLength = want;
    Log("GetModuleBuildId -> %u bytes", want);
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_GetProtectMessageOutputLength(void*, const void* options, uint32_t* outLength) {
    const MessageOptions* opts = static_cast<const MessageOptions*>(options);
    if (outLength) *outLength = (opts ? opts->dataLengthBytes : 0) + 64;
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_ProtectMessage(void*, const MessageOptions* options, void* outBuffer, uint32_t* inOutLength) {
    const uint32_t capacity = inOutLength ? *inOutLength : 0;
    const uint32_t body = options ? options->dataLengthBytes : 0;
    if (options && options->data && outBuffer && body && body <= capacity) {
        std::memcpy(outBuffer, options->data, body);
        if (inOutLength) *inOutLength = body;
    }
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_UnprotectMessage(void*, const UnprotectOptions* options, void* outBuffer, uint32_t* outLength, uint32_t) {
    const uint32_t capacity = outLength ? *outLength : 0;
    const uint32_t body = options ? options->dataLengthBytes : 0;
    if (options && options->data && outBuffer && body) {
        const uint32_t take = body < capacity ? body : capacity;
        std::memcpy(outBuffer, options->data, take);
        if (outLength) *outLength = take;
    }
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_ReceiveMessageFromServer(void*, const void*) { return kOk; }

__declspec(dllexport) uint32_t EOS_AntiCheatClient_ReceiveMessageFromPeer(void*, const void*) { return kOk; }

__declspec(dllexport) uint32_t EOS_AntiCheatClient_RegisterPeer(void*, const void*) {
    Log("RegisterPeer");
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_UnregisterPeer(void*, const void*) { return kOk; }

__declspec(dllexport) uint32_t EOS_AntiCheatClient_AddExternalIntegrityCatalog(void*, const void*) { return kOk; }

BOOL WINAPI DllMain(HINSTANCE self, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) {
        ::DisableThreadLibraryCalls(self);
        InitLogPath();
        ResolveAll();
        Log("--- proxy attached (pid %lu, %u slots, orig=%p) ---", ::GetCurrentProcessId(), kForwardCount, g_orig);
    }
    return TRUE;
}

}