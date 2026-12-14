#include "sx/store.hpp"

#include <cstdio>
#include <string>

#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {

Result<IniStore> IniStore::Load(const std::wstring& path) {
    IniStore store;
    store.path_ = path;

    UniqueHandle file(::CreateFileW(LongPath(path).c_str(), GENERIC_READ,
                                    FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_EXISTING,
                                    FILE_ATTRIBUTE_NORMAL, nullptr),
                      HandleCloser{});
    if (file.get() == INVALID_HANDLE_VALUE) {
        const DWORD error = ::GetLastError();
        if (error == ERROR_FILE_NOT_FOUND || error == ERROR_PATH_NOT_FOUND) return store;  // fresh
        return SX_WINFAIL_ERR("CreateFile(store)", error);
    }

    std::string body;
    char chunk[4096];
    for (;;) {
        DWORD got = 0;
        if (!::ReadFile(file.get(), chunk, sizeof(chunk), &got, nullptr)) return SX_WINFAIL("ReadFile");
        if (got == 0) break;
        body.append(chunk, got);
    }

    std::string section;
    for (auto rawLine : SplitView(body, '\n')) {
        const std::string_view line = Trim(rawLine);
        if (line.empty() || line.front() == ';' || line.front() == '#') continue;
        if (line.front() == '[' && line.back() == ']') {
            section = std::string(Trim(line.substr(1, line.size() - 2)));
            continue;
        }
        const size_t eq = line.find('=');
        if (eq == std::string_view::npos) continue;
        const std::string key(Trim(line.substr(0, eq)));
        const std::string value(Trim(line.substr(eq + 1)));
        if (!key.empty()) store.sections_[section][key] = value;
    }
    return store;
}

Result<std::string> IniStore::Get(std::string_view section, std::string_view key) const {
    std::lock_guard lock(mutex_);
    auto sec = sections_.find(std::string(section));
    if (sec == sections_.end()) return Fail(Code::NotFound, "section not found");
    auto it = sec->second.find(std::string(key));
    if (it == sec->second.end()) return Fail(Code::NotFound, "key not found");
    return it->second;
}

bool IniStore::Has(std::string_view section, std::string_view key) const {
    std::lock_guard lock(mutex_);
    auto sec = sections_.find(std::string(section));
    return sec != sections_.end() && sec->second.count(std::string(key)) != 0;
}

void IniStore::Set(std::string_view section, std::string_view key, std::string_view value) {
    std::lock_guard lock(mutex_);
    sections_[std::string(section)][std::string(key)] = std::string(value);
}

void IniStore::Remove(std::string_view section, std::string_view key) {
    std::lock_guard lock(mutex_);
    auto sec = sections_.find(std::string(section));
    if (sec != sections_.end()) sec->second.erase(std::string(key));
}

std::vector<std::string> IniStore::Keys(std::string_view section) const {
    std::lock_guard lock(mutex_);
    std::vector<std::string> keys;
    auto sec = sections_.find(std::string(section));
    if (sec != sections_.end()) {
        for (const auto& [key, _] : sec->second) keys.push_back(key);
    }
    return keys;
}

Status IniStore::Save() const {
    std::lock_guard lock(mutex_);
    std::string body = "; Singularity-X settings (generated)\r\n";
    for (const auto& [section, values] : sections_) {
        body += "\r\n[" + section + "]\r\n";
        for (const auto& [key, value] : values) body += key + "=" + value + "\r\n";
    }

    const std::wstring temp = path_ + L".tmp";
    UniqueHandle file(::CreateFileW(LongPath(temp).c_str(), GENERIC_WRITE, 0, nullptr, CREATE_ALWAYS,
                                    FILE_ATTRIBUTE_NORMAL, nullptr),
                      HandleCloser{});
    if (file.get() == INVALID_HANDLE_VALUE) return SX_WINFAIL("CreateFile(store write)");
    DWORD written = 0;
    if (!::WriteFile(file.get(), body.data(), static_cast<DWORD>(body.size()), &written, nullptr)) {
        return SX_WINFAIL("WriteFile(store)");
    }
    ::FlushFileBuffers(file.get());
    file.reset();
    if (!::MoveFileExW(LongPath(temp).c_str(), LongPath(path_).c_str(),
                       MOVEFILE_REPLACE_EXISTING | MOVEFILE_WRITE_THROUGH)) {
        return SX_WINFAIL("MoveFileEx(store)");
    }
    return {};
}

}  // namespace sx
