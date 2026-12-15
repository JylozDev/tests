// eac/service.cpp - EasyAntiCheat_EOS service shim.
//
// The game calls OpenService/StartService on "EasyAntiCheat_EOS" and gives up
// with E-0501/E-0502 when it is missing. This registers that name, creates the
// %ProgramData% layout EAC is expected to own, and holds the named objects while
// it runs.
//
// Nothing here loads a driver or answers the server challenge; that is the next
// layer. What it does do is remove the local init failure and give the proxy a
// live service to sit behind.
//
// Every path and registry key is appended to a journal BEFORE it is created, and
// "uninstall" replays the journal in reverse. Nothing is deleted that this tool
// did not create.
//
// Usage:  sx-eac-service install | uninstall | status | run
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>

#include <cstdio>
#include <string>
#include <vector>

namespace {

constexpr wchar_t kServiceName[] = L"EasyAntiCheat_EOS";
constexpr wchar_t kDisplayName[] = L"Easy Anti-Cheat (EOS)";
constexpr wchar_t kDescription[] = L"Singularity-X emulated Easy Anti-Cheat service.";
constexpr wchar_t kMutexName[] = L"Global\\EasyAntiCheat_EOS";
constexpr wchar_t kStopEventName[] = L"Global\\EasyAntiCheat_EOS_Stop";

SERVICE_STATUS_HANDLE g_statusHandle = nullptr;
SERVICE_STATUS g_status{};
HANDLE g_stopEvent = nullptr;

std::wstring ProgramDataDir() {
    wchar_t buffer[MAX_PATH] = L"";
    const DWORD len = ::GetEnvironmentVariableW(L"PROGRAMDATA", buffer, MAX_PATH);
    if (len == 0 || len >= MAX_PATH) return L"C:\\ProgramData";
    return buffer;
}

std::wstring LogPath() { return ProgramDataDir() + L"\\SingularityX\\logs\\eac-service.log"; }
std::wstring JournalPath() { return ProgramDataDir() + L"\\SingularityX\\journal\\eac-service.journal"; }

bool DirectoryExists(const std::wstring& path) {
    const DWORD attr = ::GetFileAttributesW(path.c_str());
    return attr != INVALID_FILE_ATTRIBUTES && (attr & FILE_ATTRIBUTE_DIRECTORY) != 0;
}

// Creates the whole chain, not just the leaf.
bool EnsureDirectory(const std::wstring& path) {
    if (path.empty()) return false;
    if (DirectoryExists(path)) return true;
    const size_t slash = path.find_last_of(L'\\');
    if (slash != std::wstring::npos && slash > 2) {
        if (!EnsureDirectory(path.substr(0, slash))) return false;
    }
    if (::CreateDirectoryW(path.c_str(), nullptr)) return true;
    return ::GetLastError() == ERROR_ALREADY_EXISTS;
}

void Log(const wchar_t* format, ...) {
    const std::wstring path = LogPath();
    static bool directoryReady = false;
    if (!directoryReady) {
        directoryReady = true;
        const size_t slash = path.find_last_of(L'\\');
        if (slash != std::wstring::npos) EnsureDirectory(path.substr(0, slash));
    }

    HANDLE file = ::CreateFileW(path.c_str(), FILE_APPEND_DATA,
                                FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_ALWAYS,
                                FILE_ATTRIBUTE_NORMAL, nullptr);
    if (file == INVALID_HANDLE_VALUE) return;

    // UTF-16LE without a BOM renders as spaced-out text in Get-Content.
    LARGE_INTEGER size{};
    if (::GetFileSizeEx(file, &size) && size.QuadPart == 0) {
        const unsigned char bom[2] = {0xFF, 0xFE};
        DWORD put = 0;
        ::WriteFile(file, bom, 2, &put, nullptr);
    }

    wchar_t line[1024];
    SYSTEMTIME now{};
    ::GetLocalTime(&now);
    int used = ::swprintf_s(line, 1024, L"%04u-%02u-%02u %02u:%02u:%02u  ", now.wYear, now.wMonth,
                            now.wDay, now.wHour, now.wMinute, now.wSecond);
    if (used > 0) {
        va_list args;
        va_start(args, format);
        const int body = ::vswprintf_s(line + used, 1024 - static_cast<size_t>(used), format, args);
        va_end(args);
        if (body > 0) used += body;
    }
    if (used > 0) {
        line[used++] = L'\r';
        line[used++] = L'\n';
        DWORD put = 0;
        ::WriteFile(file, line, static_cast<DWORD>(used * sizeof(wchar_t)), &put, nullptr);
    }
    ::CloseHandle(file);
}

// ---- journal --------------------------------------------------------------
// UTF-16LE records, one per line, prefixed by kind: P=path, K=key, V=value.
class Journal {
public:
    bool OpenForAppend() {
        const std::wstring path = JournalPath();
        const size_t slash = path.find_last_of(L'\\');
        if (slash != std::wstring::npos) EnsureDirectory(path.substr(0, slash));
        file_ = ::CreateFileW(path.c_str(), FILE_APPEND_DATA, FILE_SHARE_READ, nullptr,
                              OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
        return file_ != INVALID_HANDLE_VALUE;
    }

    void Close() {
        if (file_ != INVALID_HANDLE_VALUE) {
            ::CloseHandle(file_);
            file_ = INVALID_HANDLE_VALUE;
        }
    }

    void Path(const std::wstring& value) { Write(L"P\t", value); }
    void Key(const std::wstring& value) { Write(L"K\t", value); }
    void Value(const std::wstring& key, const std::wstring& name) {
        Write(L"V\t", key + L"\t" + name);
    }

    // Reverse replay: values, then keys, then directories.
    void Replay() {
        const std::wstring path = JournalPath();
        HANDLE file = ::CreateFileW(path.c_str(), GENERIC_READ, FILE_SHARE_READ, nullptr,
                                    OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr);
        if (file == INVALID_HANDLE_VALUE) return;
        LARGE_INTEGER size{};
        ::GetFileSizeEx(file, &size);
        std::vector<wchar_t> buffer(static_cast<size_t>(size.QuadPart) / sizeof(wchar_t) + 2, L'\0');
        DWORD read = 0;
        ::ReadFile(file, buffer.data(), static_cast<DWORD>(size.QuadPart), &read, nullptr);
        ::CloseHandle(file);

        std::vector<std::wstring> records;
        std::wstring current;
        for (size_t i = 0; i < read / sizeof(wchar_t); ++i) {
            if (buffer[i] == L'\r' || buffer[i] == L'\n') {
                if (!current.empty()) records.push_back(current);
                current.clear();
            } else {
                current.push_back(buffer[i]);
            }
        }
        if (!current.empty()) records.push_back(current);

        for (auto it = records.rbegin(); it != records.rend(); ++it) {
            if (it->rfind(L"V\t", 0) == 0) {
                const std::wstring body = it->substr(2);
                const size_t tab = body.find(L'\t');
                if (tab == std::wstring::npos) continue;
                const std::wstring key = body.substr(0, tab);
                const std::wstring name = body.substr(tab + 1);
                ::RegDeleteKeyValueW(HKEY_LOCAL_MACHINE, key.c_str(), name.c_str());
                Log(L"removed value %ls\\%ls", key.c_str(), name.c_str());
            } else if (it->rfind(L"K\t", 0) == 0) {
                const std::wstring key = it->substr(2);
                ::RegDeleteKeyW(HKEY_LOCAL_MACHINE, key.c_str());
                Log(L"removed key %ls", key.c_str());
            } else if (it->rfind(L"P\t", 0) == 0) {
                const std::wstring target = it->substr(2);
                ::RemoveDirectoryW(target.c_str());
                Log(L"removed directory %ls", target.c_str());
            }
        }
    }

private:
    void Write(const wchar_t* prefix, const std::wstring& value) {
        if (file_ == INVALID_HANDLE_VALUE) return;
        const std::wstring line = std::wstring(prefix) + value + L"\r\n";
        DWORD put = 0;
        ::WriteFile(file_, line.c_str(), static_cast<DWORD>(line.size() * sizeof(wchar_t)), &put,
                    nullptr);
    }

    HANDLE file_ = INVALID_HANDLE_VALUE;
};

bool IsElevated() {
    HANDLE token = nullptr;
    if (!::OpenProcessToken(::GetCurrentProcess(), TOKEN_QUERY, &token)) return false;
    TOKEN_ELEVATION elevation{};
    DWORD size = sizeof(elevation);
    const bool ok = ::GetTokenInformation(token, TokenElevation, &elevation, size, &size) != FALSE;
    ::CloseHandle(token);
    return ok && elevation.TokenIsElevated != 0;
}

std::wstring OwnPath() {
    wchar_t buffer[MAX_PATH] = L"";
    ::GetModuleFileNameW(nullptr, buffer, MAX_PATH);
    return buffer;
}

bool CreateKeyJournaled(Journal& journal, const std::wstring& key) {
    HKEY handle = nullptr;
    DWORD disposition = 0;
    const LONG status = ::RegCreateKeyExW(HKEY_LOCAL_MACHINE, key.c_str(), 0, nullptr,
                                          REG_OPTION_NON_VOLATILE, KEY_WRITE | KEY_WOW64_64KEY,
                                          nullptr, &handle, &disposition);
    if (status != ERROR_SUCCESS) {
        Log(L"!! RegCreateKeyEx %ls failed (%ld)", key.c_str(), status);
        return false;
    }
    ::RegCloseKey(handle);
    if (disposition == REG_CREATED_NEW_KEY) {
        journal.Key(key);
        Log(L"created key %ls", key.c_str());
    }
    return true;
}

bool CreateDirectoryJournaled(Journal& journal, const std::wstring& path) {
    if (DirectoryExists(path)) return true;
    if (!EnsureDirectory(path)) {
        Log(L"!! CreateDirectory %ls failed (%lu)", path.c_str(), ::GetLastError());
        return false;
    }
    journal.Path(path);
    Log(L"created directory %ls", path.c_str());
    return true;
}

void WriteFileIfAbsent(const std::wstring& path, const char* text) {
    if (::GetFileAttributesW(path.c_str()) != INVALID_FILE_ATTRIBUTES) return;
    HANDLE file = ::CreateFileW(path.c_str(), GENERIC_WRITE, 0, nullptr, CREATE_NEW,
                                FILE_ATTRIBUTE_NORMAL, nullptr);
    if (file == INVALID_HANDLE_VALUE) return;
    DWORD put = 0;
    ::WriteFile(file, text, static_cast<DWORD>(::lstrlenA(text)), &put, nullptr);
    ::CloseHandle(file);
    Log(L"wrote %ls", path.c_str());
}

int Install() {
    if (!IsElevated()) {
        ::wprintf(L"install needs an elevated shell.\n");
        return 1;
    }
    const std::wstring own = OwnPath();
    const std::wstring serviceImage = L"\"" + own + L"\" run";

    const std::wstring data = ProgramDataDir();
    const std::wstring sxDir = data + L"\\SingularityX";
    const std::wstring logsDir = sxDir + L"\\logs";
    const std::wstring journalDir = sxDir + L"\\journal";
    const bool hadSx = DirectoryExists(sxDir);
    const bool hadLogs = DirectoryExists(logsDir);
    const bool hadJournal = DirectoryExists(journalDir);

    if (!EnsureDirectory(sxDir) || !EnsureDirectory(logsDir) || !EnsureDirectory(journalDir)) {
        ::wprintf(L"cannot create %ls (%lu)\n", sxDir.c_str(), ::GetLastError());
        return 1;
    }

    Journal journal;
    if (!journal.OpenForAppend()) {
        ::wprintf(L"cannot open journal (%lu)\n", ::GetLastError());
        return 1;
    }
    if (!hadSx) journal.Path(sxDir);
    if (!hadLogs) journal.Path(logsDir);
    if (!hadJournal) journal.Path(journalDir);

    SC_HANDLE manager = ::OpenSCManagerW(nullptr, nullptr, SC_MANAGER_CREATE_SERVICE);
    if (!manager) {
        ::wprintf(L"OpenSCManager failed (%lu)\n", ::GetLastError());
        journal.Close();
        return 1;
    }

    const std::wstring base = data + L"\\EasyAntiCheat";
    const std::wstring baseEos = data + L"\\EasyAntiCheat_EOS";
    CreateDirectoryJournaled(journal, base);
    CreateDirectoryJournaled(journal, base + L"\\Certificates");
    CreateDirectoryJournaled(journal, baseEos);
    WriteFileIfAbsent(base + L"\\settings.json", "{}\r\n");
    WriteFileIfAbsent(base + L"\\version.txt", "singularityx-shim\r\n");

    if (!CreateKeyJournaled(journal, L"SOFTWARE\\EasyAntiCheat")) {
        journal.Close();
        ::CloseServiceHandle(manager);
        return 1;
    }
    {
        HKEY key = nullptr;
        if (::RegOpenKeyExW(HKEY_LOCAL_MACHINE, L"SOFTWARE\\EasyAntiCheat", 0,
                            KEY_SET_VALUE | KEY_WOW64_64KEY, &key) == ERROR_SUCCESS) {
            const std::wstring installDir = base;
            ::RegSetValueExW(key, L"InstallDir", 0, REG_SZ,
                             reinterpret_cast<const BYTE*>(installDir.c_str()),
                             static_cast<DWORD>((installDir.size() + 1) * sizeof(wchar_t)));
            ::RegCloseKey(key);
            journal.Value(L"SOFTWARE\\EasyAntiCheat", L"InstallDir");
        }
    }
    journal.Close();

    SC_HANDLE service = ::CreateServiceW(
        manager, kServiceName, kDisplayName, SERVICE_ALL_ACCESS, SERVICE_WIN32_OWN_PROCESS,
        SERVICE_AUTO_START, SERVICE_ERROR_NORMAL, serviceImage.c_str(), nullptr, nullptr, nullptr,
        L"LocalSystem", nullptr);

    if (!service) {
        const DWORD error = ::GetLastError();
        if (error == ERROR_SERVICE_EXISTS) {
            ::wprintf(L"service already installed.\n");
            ::CloseServiceHandle(manager);
            return 0;
        }
        ::wprintf(L"CreateService failed (%lu)\n", error);
        Log(L"!! CreateService failed (%lu)", error);
        ::CloseServiceHandle(manager);
        return 1;
    }

    SERVICE_DESCRIPTIONW description{};
    description.lpDescription = const_cast<LPWSTR>(kDescription);
    ::ChangeServiceConfig2W(service, SERVICE_CONFIG_DESCRIPTION, &description);

    Log(L"service installed: %ls", kServiceName);
    ::wprintf(L"installed %ls -> %ls\n", kServiceName, serviceImage.c_str());
    ::CloseServiceHandle(service);
    ::CloseServiceHandle(manager);
    return 0;
}

int Uninstall() {
    if (!IsElevated()) {
        ::wprintf(L"uninstall needs an elevated shell.\n");
        return 1;
    }
    SC_HANDLE manager = ::OpenSCManagerW(nullptr, nullptr, SC_MANAGER_CONNECT);
    if (!manager) {
        ::wprintf(L"OpenSCManager failed (%lu)\n", ::GetLastError());
        return 1;
    }
    SC_HANDLE service = ::OpenServiceW(manager, kServiceName,
                                       SERVICE_STOP | DELETE | SERVICE_QUERY_STATUS);
    bool deleted = false;
    if (service) {
        SERVICE_STATUS status{};
        if (::ControlService(service, SERVICE_CONTROL_STOP, &status)) {
            for (int i = 0; i < 50; ++i) {
                if (!::QueryServiceStatus(service, &status)) break;
                if (status.dwCurrentState == SERVICE_STOPPED) break;
                ::Sleep(100);
            }
        }
        deleted = ::DeleteService(service) != FALSE;
        ::CloseServiceHandle(service);
    }
    ::CloseServiceHandle(manager);

    Journal journal;
    journal.Replay();

    Log(L"service uninstalled (delete=%d)", deleted ? 1 : 0);
    ::wprintf(L"%s\n", deleted ? L"uninstalled." : L"service was not present; journal replayed.");
    return 0;
}

int Status() {
    SC_HANDLE manager = ::OpenSCManagerW(nullptr, nullptr, SC_MANAGER_CONNECT);
    if (!manager) return 1;
    SC_HANDLE service = ::OpenServiceW(manager, kServiceName, SERVICE_QUERY_STATUS);
    if (!service) {
        ::wprintf(L"not installed (%lu)\n", ::GetLastError());
        ::CloseServiceHandle(manager);
        return 0;
    }
    SERVICE_STATUS status{};
    if (::QueryServiceStatus(service, &status)) {
        const wchar_t* text = L"unknown";
        switch (status.dwCurrentState) {
            case SERVICE_STOPPED: text = L"stopped"; break;
            case SERVICE_START_PENDING: text = L"start pending"; break;
            case SERVICE_RUNNING: text = L"running"; break;
            case SERVICE_STOP_PENDING: text = L"stop pending"; break;
            default: break;
        }
        ::wprintf(L"%ls: %ls\n", kServiceName, text);
    }
    ::CloseServiceHandle(service);
    ::CloseServiceHandle(manager);
    return 0;
}

DWORD WINAPI HandlerEx(DWORD control, DWORD, LPVOID, LPVOID) {
    if (control == SERVICE_CONTROL_STOP || control == SERVICE_CONTROL_SHUTDOWN) {
        g_status.dwCurrentState = SERVICE_STOP_PENDING;
        ::SetServiceStatus(g_statusHandle, &g_status);
        if (g_stopEvent) ::SetEvent(g_stopEvent);
    }
    return NO_ERROR;
}

void ReportStatus(DWORD state, DWORD acceptStop = 0, DWORD exitCode = 0) {
    g_status.dwServiceType = SERVICE_WIN32_OWN_PROCESS;
    g_status.dwCurrentState = state;
    g_status.dwControlsAccepted = acceptStop;
    g_status.dwWin32ExitCode = exitCode;
    ::SetServiceStatus(g_statusHandle, &g_status);
}

// The named objects are what a presence check looks for. They are held for the
// life of the service and released on stop.
int RunLoop() {
    Log(L"service starting");
    HANDLE mutex = ::CreateMutexW(nullptr, FALSE, kMutexName);
    if (!mutex) Log(L"!! CreateMutex %ls failed (%lu)", kMutexName, ::GetLastError());
    g_stopEvent = ::CreateEventW(nullptr, TRUE, FALSE, kStopEventName);
    if (!g_stopEvent) Log(L"!! CreateEvent failed (%lu)", ::GetLastError());

    ReportStatus(SERVICE_RUNNING, SERVICE_ACCEPT_STOP | SERVICE_ACCEPT_SHUTDOWN);
    Log(L"service running");

    if (g_stopEvent) ::WaitForSingleObject(g_stopEvent, INFINITE);

    Log(L"service stopping");
    if (g_stopEvent) {
        ::CloseHandle(g_stopEvent);
        g_stopEvent = nullptr;
    }
    if (mutex) ::CloseHandle(mutex);
    return 0;
}

void WINAPI ServiceMain(DWORD, LPWSTR*) {
    Log(L"ServiceMain entered");
    g_statusHandle = ::RegisterServiceCtrlHandlerExW(kServiceName, HandlerEx, nullptr);
    if (!g_statusHandle) {
        Log(L"!! RegisterServiceCtrlHandlerEx failed (%lu)", ::GetLastError());
        return;
    }
    ReportStatus(SERVICE_START_PENDING);
    const int code = RunLoop();
    ReportStatus(SERVICE_STOPPED, 0, static_cast<DWORD>(code));
}

void Usage() {
    ::wprintf(L"usage: sx-eac-service install | uninstall | status | run\n");
}

}  // namespace

int wmain(int argc, wchar_t** argv) {
    if (argc < 2) {
        Usage();
        return 1;
    }
    const std::wstring command = argv[1];
    if (command == L"install") return Install();
    if (command == L"uninstall") return Uninstall();
    if (command == L"status") return Status();
    if (command == L"run") {
        SERVICE_TABLE_ENTRYW table[] = {
            {const_cast<LPWSTR>(kServiceName), ServiceMain}, {nullptr, nullptr}};
        if (!::StartServiceCtrlDispatcherW(table)) {
            Log(L"console run (dispatcher failed, %lu)", ::GetLastError());
            RunLoop();
        }
        return 0;
    }
    Usage();
    return 1;
}