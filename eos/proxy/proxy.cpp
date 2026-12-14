// EOS proxy — phase 2/3 surface.
//
// Loaded by the game in place of EOSSDK-Win64-Shipping.dll (the original is
// renamed *_orig.dll and every export here forwards to it, see exports.def).
//
// Only the anti-cheat client is reimplemented: with no _EOS.sys and no EAC
// service the real SDK reports AntiCheatInitializationFailed and the game
// refuses to boot. The stubs below answer "healthy" deterministically and pass
// message bodies through unchanged, which is enough for the client to proceed.
//
// Nothing here touches the kernel; calls are appended to
// %LOCALAPPDATA%\SingularityX\logs\eos-proxy.log for the probe console.
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>

#include <cstdint>
#include <cstdio>
#include <cstring>

namespace {

constexpr uint32_t kOk = 0;  // EOS_EResult::EOS_Success

#include "slots.inc"

HMODULE g_orig = nullptr;
FARPROC g_slots[kForwardCount > 0 ? kForwardCount : 1] = {};

SRWLOCK g_logLock = SRWLOCK_INIT;
wchar_t g_logPath[MAX_PATH] = L"";
uint32_t g_calls = 0;

/** Loads the real SDK next to us and fills every thunk slot. */
void ResolveAll() {
    wchar_t own[MAX_PATH] = L"";
    if (!::GetModuleFileNameW(::GetModuleHandleW(L"EOSSDK-Win64-Shipping.dll"), own, MAX_PATH)) return;
    wchar_t* slash = wcsrchr(own, L'\\');
    if (!slash) return;
    *slash = L'\0';

    wchar_t orig[MAX_PATH] = L"";
    if (::swprintf_s(orig, MAX_PATH, L"%s\\EOSSDK-Win64-Shipping_orig.dll", own) <= 0) return;
    g_orig = ::LoadLibraryW(orig);
    if (!g_orig) {
        wchar_t alt[MAX_PATH] = L"";
        if (::swprintf_s(alt, MAX_PATH, L"%s\\EOSSDK-Win64-Shipping.dll.orig", own) > 0) {
            g_orig = ::LoadLibraryW(alt);
        }
    }
    if (!g_orig) return;
    for (unsigned i = 0; i < kForwardCount; ++i) {
        g_slots[i] = ::GetProcAddress(g_orig, kForwardNames[i]);
    }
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

// Mirrors of the option structs we read (only Data/Length are used).
struct MessageOptions {
    int32_t apiVersion;
    const void* data;
    uint32_t dataLengthBytes;
    uint32_t outBufferLengthBytes;
};
struct UnprotectOptions {
    int32_t apiVersion;
    const void* data;
    uint32_t dataLengthBytes;
};
struct BeginSessionOptions {
    int32_t apiVersion;
    void* localUserId;
    int32_t mode;
};

}  // namespace

extern "C" {

__declspec(dllexport) uint32_t EOS_AntiCheatClient_BeginSession(void*,
                                                                const BeginSessionOptions* options) {
    Log("BeginSession mode=%d (stubbed -> Success)", options ? options->mode : -1);
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_EndSession(void*, const void*) {
    Log("EndSession (stubbed -> Success)");
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_PollStatus(void*, const void*,
                                                              void* outStatus) {
    if (++g_calls % 240 == 1) Log("PollStatus #%u", g_calls);
    if (outStatus) std::memset(outStatus, 0, 32);  // zeroed = "no news"
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_GetModuleBuildId(void*, char* outBuffer,
                                                                    uint32_t* inOutLength) {
    static const char kId[] = "singularityx+eac-emulation";
    const uint32_t have = inOutLength ? *inOutLength : 0;
    const uint32_t want = static_cast<uint32_t>(sizeof(kId) - 1);
    if (outBuffer && have) std::memcpy(outBuffer, kId, have < want ? have : want);
    if (inOutLength) *inOutLength = want;
    Log("GetModuleBuildId -> %u bytes", want);
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_GetProtectMessageOutputLength(
    void*, const void* options, uint32_t* outLength) {
    const MessageOptions* opts = static_cast<const MessageOptions*>(options);
    const uint32_t body = opts ? opts->dataLengthBytes : 0;
    const uint32_t want = body + 64;  // headroom for a MAC the server may expect
    if (outLength) *outLength = want;
    Log("GetProtectMessageOutputLength body=%u -> %u", body, want);
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_ProtectMessage(void*,
                                                                  const MessageOptions* options,
                                                                  void* outBuffer,
                                                                  uint32_t* inOutLength) {
    const uint32_t capacity = inOutLength ? *inOutLength : 0;
    const uint32_t body = options ? options->dataLengthBytes : 0;
    if (options && options->data && outBuffer && body && body <= capacity) {
        std::memcpy(outBuffer, options->data, body);
        if (inOutLength) *inOutLength = body;  // pass-through, no trailing MAC
    }
    if (++g_calls % 240 == 0) Log("ProtectMessage body=%u cap=%u", body, capacity);
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_UnprotectMessage(void*,
                                                                    const UnprotectOptions* options,
                                                                    void* outBuffer,
                                                                    uint32_t* outLength, uint32_t) {
    const uint32_t capacity = outLength ? *outLength : 0;
    const uint32_t body = options ? options->dataLengthBytes : 0;
    if (options && options->data && outBuffer && body) {
        const uint32_t take = body < capacity ? body : capacity;
        std::memcpy(outBuffer, options->data, take);
        if (outLength) *outLength = take;
    }
    if (++g_calls % 240 == 0) Log("UnprotectMessage body=%u cap=%u", body, capacity);
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_ReceiveMessageFromServer(void*, const void*) {
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_ReceiveMessageFromPeer(void*, const void*) {
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_RegisterPeer(void*, const void*) {
    Log("RegisterPeer");
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_UnregisterPeer(void*, const void*) {
    return kOk;
}

__declspec(dllexport) uint32_t EOS_AntiCheatClient_AddExternalIntegrityCatalog(void*, const void*) {
    Log("AddExternalIntegrityCatalog");
    return kOk;
}

BOOL WINAPI DllMain(HINSTANCE self, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) {
        ::DisableThreadLibraryCalls(self);
        InitLogPath();
        ResolveAll();
        Log("--- proxy attached (pid %lu, %u slots, orig=%p) ---", ::GetCurrentProcessId(),
            kForwardCount, g_orig);
    }
    return TRUE;
}

}  // extern "C"

