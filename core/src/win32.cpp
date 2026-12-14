#include "sx/win32.hpp"

#include <bcrypt.h>

#include <cstdio>
#include <vector>

namespace sx {

std::string ToUtf8(std::wstring_view text) {
    if (text.empty()) return {};
    const int need = ::WideCharToMultiByte(CP_UTF8, 0, text.data(), static_cast<int>(text.size()),
                                           nullptr, 0, nullptr, nullptr);
    if (need <= 0) return {};
    std::string out(static_cast<size_t>(need), '\0');
    ::WideCharToMultiByte(CP_UTF8, 0, text.data(), static_cast<int>(text.size()), out.data(), need,
                          nullptr, nullptr);
    return out;
}

std::wstring ToUtf16(std::string_view text) {
    if (text.empty()) return {};
    const int need = ::MultiByteToWideChar(CP_UTF8, 0, text.data(), static_cast<int>(text.size()),
                                           nullptr, 0);
    if (need <= 0) return {};
    std::wstring out(static_cast<size_t>(need), L'\0');
    ::MultiByteToWideChar(CP_UTF8, 0, text.data(), static_cast<int>(text.size()), out.data(), need);
    return out;
}

Result<std::wstring> ToUtf16Checked(std::string_view utf8) {
    if (utf8.empty()) return std::wstring{};
    const int need = ::MultiByteToWideChar(CP_UTF8, MB_ERR_INVALID_CHARS, utf8.data(),
                                           static_cast<int>(utf8.size()), nullptr, 0);
    if (need <= 0) {
        return SX_WINFAIL_ERR("MultiByteToWideChar (invalid UTF-8)", ::GetLastError());
    }
    std::wstring out(static_cast<size_t>(need), L'\0');
    ::MultiByteToWideChar(CP_UTF8, MB_ERR_INVALID_CHARS, utf8.data(), static_cast<int>(utf8.size()),
                          out.data(), need);
    return out;
}

std::string Win32Text(DWORD error) {
    wchar_t* buffer = nullptr;
    const DWORD flags = FORMAT_MESSAGE_ALLOCATE_BUFFER | FORMAT_MESSAGE_FROM_SYSTEM |
                        FORMAT_MESSAGE_IGNORE_INSERTS;
    const DWORD len = ::FormatMessageW(flags, nullptr, error, 0,
                                       reinterpret_cast<wchar_t*>(&buffer), 0, nullptr);
    std::string text = len ? ToUtf8(std::wstring_view(buffer, len)) : std::string("<no text>");
    if (buffer) ::LocalFree(buffer);
    while (!text.empty() && (text.back() == '\r' || text.back() == '\n')) text.pop_back();
    return text;
}

Status Win32Fail(const char* what, DWORD error, const char* file, int line) {
    char code[16];
    std::snprintf(code, sizeof(code), "0x%08lx", static_cast<unsigned long>(error));
    std::string detail;
    detail += what;
    detail += " failed: ";
    detail += code;
    detail += " ";
    detail += Win32Text(error);
    detail += " (";
    detail += file;
    detail += ":";
    detail += std::to_string(line);
    detail += ")";
    const Code mapped = (error == ERROR_ACCESS_DENIED)              ? Code::AccessDenied
                        : (error == ERROR_FILE_NOT_FOUND || error == ERROR_PATH_NOT_FOUND)
                            ? Code::NotFound
                            : (error == ERROR_ALREADY_EXISTS)       ? Code::AlreadyExists
                                                                   : Code::Platform;
    return {mapped, detail, detail};
}

bool IsElevated() {
    HANDLE token = nullptr;
    if (!::OpenProcessToken(::GetCurrentProcess(), TOKEN_QUERY, &token)) return false;
    TOKEN_ELEVATION elevation{};
    DWORD returned = 0;
    const bool ok = ::GetTokenInformation(token, TokenElevation, &elevation, sizeof(elevation),
                                          &returned) != FALSE;
    ::CloseHandle(token);
    return ok && elevation.TokenIsElevated != 0;
}

std::wstring LongPath(const std::wstring& path) {
    if (path.size() < 2 || path.rfind(L"\\\\?\\", 0) == 0) return path;
    if (path.size() >= MAX_PATH) return L"\\\\?\\" + path;
    return path;
}

bool FileExists(const std::wstring& path) {
    const DWORD attrs = ::GetFileAttributesW(LongPath(path).c_str());
    return attrs != INVALID_FILE_ATTRIBUTES && (attrs & FILE_ATTRIBUTE_DIRECTORY) == 0;
}

bool DirExists(const std::wstring& path) {
    const DWORD attrs = ::GetFileAttributesW(LongPath(path).c_str());
    return attrs != INVALID_FILE_ATTRIBUTES && (attrs & FILE_ATTRIBUTE_DIRECTORY) != 0;
}

std::string GetEnvUtf8(const wchar_t* name) {
    const DWORD need = ::GetEnvironmentVariableW(name, nullptr, 0);
    if (need == 0) return {};
    std::wstring buffer(need, L'\0');
    const DWORD written = ::GetEnvironmentVariableW(name, buffer.data(), need);
    buffer.resize(written);
    return ToUtf8(buffer);
}

}  // namespace sx
