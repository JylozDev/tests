#include <windows.h>
#include <cstdarg>
#include <cstdio>

static void Log(const wchar_t* fmt, ...) {
    wchar_t line[4096];
    va_list a; va_start(a, fmt);
    _vsnwprintf_s(line, 4096, _TRUNCATE, fmt, a);
    va_end(a);
    wchar_t path[MAX_PATH] = L"";
    if (!::GetEnvironmentVariableW(L"LOCALAPPDATA", path, MAX_PATH)) return;
    ::wcscat_s(path, L"\\SingularityX\\logs\\stub.log");
    HANDLE f = ::CreateFileW(path, FILE_APPEND_DATA, FILE_SHARE_READ, nullptr, OPEN_ALWAYS, 0, nullptr);
    if (f == INVALID_HANDLE_VALUE) return;
    DWORD w = 0;
    ::WriteFile(f, line, static_cast<DWORD>(wcslen(line) * sizeof(wchar_t)), &w, nullptr);
    ::WriteFile(f, L"\r\n", 4, &w, nullptr);
    ::CloseHandle(f);
}

int wmain(int argc, wchar_t** argv) {
    Log(L"=== stub pid=%lu argc=%d", ::GetCurrentProcessId(), argc);
    for (int i = 0; i < argc; ++i) Log(L"argv[%d]=%s", i, argv[i]);
    Log(L"cmdline: %s", ::GetCommandLineW());
    ::Sleep(10000);
    Log(L"exit");
    return 0;
}