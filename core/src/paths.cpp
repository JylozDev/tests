#include "sx/paths.hpp"

#include <shlobj.h>

#include <cstdio>
#include <vector>

#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {
namespace {

Result<std::wstring> KnownFolder(REFKNOWNFOLDERID id) {
    PWSTR raw = nullptr;
    const HRESULT hr = ::SHGetKnownFolderPath(id, KF_FLAG_CREATE, nullptr, &raw);
    if (FAILED(hr) || !raw) {
        if (raw) ::CoTaskMemFree(raw);
        char code[16];
        std::snprintf(code, sizeof(code), "0x%08lx", static_cast<unsigned long>(hr));
        return Fail(Code::Platform, std::string("SHGetKnownFolderPath failed: ") + code);
    }
    std::wstring path(raw);
    ::CoTaskMemFree(raw);
    return path;
}

}  // namespace

std::wstring ExeDir() {
    std::wstring buffer(32768, L'\0');
    const DWORD written = ::GetModuleFileNameW(nullptr, buffer.data(), static_cast<DWORD>(buffer.size()));
    buffer.resize(written);
    const size_t slash = buffer.find_last_of(L"\\/");
    if (slash == std::wstring::npos) return L".";
    buffer.resize(slash);
    return buffer;
}

Result<DirPaths> ResolveDirs() {
    auto local = KnownFolder(FOLDERID_LocalAppData);
    if (!local.ok()) return local.status();
    DirPaths dirs;
    dirs.root = JoinPath(local.value(), L"SingularityX");
    dirs.state = JoinPath(dirs.root, L"state");
    dirs.logs = JoinPath(dirs.root, L"logs");
    dirs.backup = JoinPath(dirs.root, L"backup");
    dirs.data = JoinPath(dirs.root, L"data");
    return dirs;
}

Result<std::wstring> EnsureDir(const std::wstring& path) {
    const std::wstring full = LongPath(path);
    if (::CreateDirectoryW(full.c_str(), nullptr)) return path;
    const DWORD error = ::GetLastError();
    if (error == ERROR_ALREADY_EXISTS && DirExists(path)) return path;

    // Create parents first (CreateDirectory only handles one level).
    const size_t slash = path.find_last_of(L"\\/");
    if (slash != std::wstring::npos && slash > 3) {
        auto parent = EnsureDir(path.substr(0, slash));
        if (parent.ok() && ::CreateDirectoryW(full.c_str(), nullptr)) return path;
        if (DirExists(path)) return path;
    }
    return SX_WINFAIL_ERR("CreateDirectory", error);
}

Result<DirPaths> EnsureDirs() {
    auto dirs = ResolveDirs();
    if (!dirs.ok()) return dirs.status();
    for (const auto& path : {dirs.value().root, dirs.value().state, dirs.value().logs,
                             dirs.value().backup, dirs.value().data}) {
        auto created = EnsureDir(path);
        if (!created.ok()) return created.status();
    }
    return dirs;
}

Result<bool> FileExistsChecked(const std::wstring& path) {
    const DWORD attrs = ::GetFileAttributesW(LongPath(path).c_str());
    if (attrs == INVALID_FILE_ATTRIBUTES) {
        const DWORD error = ::GetLastError();
        if (error == ERROR_FILE_NOT_FOUND || error == ERROR_PATH_NOT_FOUND) return false;
        return SX_WINFAIL_ERR("GetFileAttributes", error);
    }
    return (attrs & FILE_ATTRIBUTE_DIRECTORY) == 0;
}

std::wstring JoinPath(const std::wstring& base, const std::wstring& leaf) {
    if (base.empty()) return leaf;
    if (leaf.empty()) return base;
    const wchar_t last = base.back();
    return (last == L'\\' || last == L'/') ? base + leaf : base + L"\\" + leaf;
}

std::wstring JoinPath(const std::wstring& base, const std::wstring& mid, const std::wstring& leaf) {
    return JoinPath(JoinPath(base, mid), leaf);
}

std::string NormalisedKey(const std::wstring& path) {
    return PathKey(ToUtf8(path));
}

Result<std::wstring> BackupDirFor(const std::string& buildHash) {
    auto dirs = EnsureDirs();
    if (!dirs.ok()) return dirs.status();
    const std::wstring leaf = buildHash.empty() ? L"unknown" : ToUtf16(buildHash);
    return EnsureDir(JoinPath(dirs.value().backup, leaf));
}

std::vector<std::wstring> DataCandidates(const std::wstring& leaf) {
    std::vector<std::wstring> candidates;
    candidates.push_back(JoinPath(ExeDir(), L"data", leaf));
    if (auto dirs = ResolveDirs(); dirs.ok()) candidates.push_back(JoinPath(dirs.value().data, leaf));
    return candidates;
}

}  // namespace sx
