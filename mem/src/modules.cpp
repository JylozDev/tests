#include "sx/mem/modules.hpp"

#include <windows.h>
#include <tlhelp32.h>

#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx::mem {
namespace {

class Snapshot {
public:
    explicit Snapshot(uint32_t pid)
        : handle_(::CreateToolhelp32Snapshot(TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32, pid)) {}
    ~Snapshot() {
        if (handle_ != INVALID_HANDLE_VALUE) ::CloseHandle(handle_);
    }
    Snapshot(const Snapshot&) = delete;
    Snapshot& operator=(const Snapshot&) = delete;
    HANDLE get() const noexcept { return handle_; }
    bool valid() const noexcept { return handle_ != INVALID_HANDLE_VALUE; }

private:
    HANDLE handle_ = INVALID_HANDLE_VALUE;
};

size_t RegionSpan(HANDLE gameHandle, uintptr_t base, size_t declared) {
    if (!gameHandle || declared) return declared;
    MEMORY_BASIC_INFORMATION info{};
    if (::VirtualQueryEx(gameHandle, reinterpret_cast<LPCVOID>(base), &info, sizeof(info)) == 0) return 0;
    return info.RegionSize;
}

}  // namespace

Result<std::vector<ModuleInfo>> SnapshotModules(uint32_t pid, HANDLE gameHandle) {
    Snapshot snapshot(pid);
    if (!snapshot.valid()) return SX_WINFAIL("CreateToolhelp32Snapshot(module)");

    std::vector<ModuleInfo> modules;
    MODULEENTRY32W entry{};
    entry.dwSize = sizeof(entry);
    if (!::Module32FirstW(snapshot.get(), &entry)) return SX_WINFAIL("Module32First");
    do {
        ModuleInfo info;
        info.base = reinterpret_cast<uintptr_t>(entry.modBaseAddr);
        info.size = RegionSpan(gameHandle, info.base, entry.modBaseSize);
        info.name = ToUtf8(std::wstring_view(entry.szModule));
        info.fullPath = entry.szExePath;
        modules.push_back(std::move(info));
    } while (::Module32NextW(snapshot.get(), &entry));
    return modules;
}

Result<ModuleInfo> MainModule(uint32_t pid, HANDLE gameHandle) {
    auto modules = SnapshotModules(pid, gameHandle);
    if (!modules.ok()) return modules.status();
    if (modules.value().empty()) return Fail(Code::NotFound, "no modules");
    return modules.value().front();
}

}  // namespace sx::mem
