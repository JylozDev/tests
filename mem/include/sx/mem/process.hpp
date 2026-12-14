#pragma once
// Single-handle game process. Right mask is chosen so enumeration, reads and
// writes all travel over ONE kernel handle (acceptance criterion).
//  - QUERY_LIMITED_INFORMATION: EnumProcessModulesEx on Vista+, QueryFullProcessImageNameW
//  - VM_READ:  ReadProcessMemory / VirtualQueryEx
//  - VM_OPERATION: later write primitives (teleport)
//  - SYNCHRONIZE: wait-for-exit without a second open
// PEB/TEB are never touched; modules come from a Toolhelp snapshot instead.
#include <cstdint>
#include <cstring>
#include <span>
#include <string>
#include <vector>

#include "sx/result.hpp"
#include "sx/win32.hpp"

namespace sx::mem {

constexpr DWORD kGameAccess =
    PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_VM_READ | PROCESS_VM_OPERATION | SYNCHRONIZE;

struct RegionInfo {
    uintptr_t base = 0;
    size_t size = 0;
    DWORD protect = 0;
    DWORD state = 0;
    DWORD type = 0;
};

struct ReadRequest {
    uintptr_t address = 0;
    size_t size = 0;
};
struct ReadResult {
    uintptr_t address = 0;
    std::vector<uint8_t> bytes;
    bool ok = false;
    DWORD error = 0;
};

class GameProcess {
public:
    GameProcess() = default;
    ~GameProcess();
    GameProcess(GameProcess&& other) noexcept;
    GameProcess& operator=(GameProcess&& other) noexcept;
    GameProcess(const GameProcess&) = delete;
    GameProcess& operator=(const GameProcess&) = delete;

    /** Opens exactly one handle. Existing handles are closed first. */
    Status Open(uint32_t pid);
    Status OpenByName(const std::wstring& exeName);
    void Close();

    bool valid() const noexcept { return handle_ != nullptr; }
    uint32_t pid() const noexcept { return pid_; }
    HANDLE handle() const noexcept { return handle_; }
    /** The one and only handle, borrowed for duplicate-free use elsewhere. */
    HANDLE borrow() const noexcept { return handle_; }

    Result<std::wstring> ImagePath() const;
    Result<RegionInfo> QueryRegion(uintptr_t address) const;

    /** Batched read: one call site, N requests, per-item success flags. */
    Result<std::vector<ReadResult>> ReadBatch(const std::vector<ReadRequest>& requests) const;
    Result<std::vector<uint8_t>> Read(uintptr_t address, size_t size) const;
    Status Write(uintptr_t address, std::span<const uint8_t> bytes) const;

    template <typename T>
    Result<T> ReadObject(uintptr_t address) const {
        auto bytes = Read(address, sizeof(T));
        if (!bytes.ok()) return bytes.status();
        T value{};
        std::memcpy(&value, bytes.value().data(), sizeof(T));
        return value;
    }

    /** Waits up to `timeoutMs`; 0 means poll. Returns true when still alive. */
    bool Alive(uint32_t timeoutMs = 0) const;

    /** Modules whose base falls inside [address, address+len) — chain walking. */
    Result<std::wstring> ModuleForAddress(uintptr_t address) const;

    /** Toolhelp enumeration by pid, no game handle involved. */
    static Result<std::vector<uint32_t>> FindProcessesByName(const std::wstring& exeName);

private:
    HANDLE handle_ = nullptr;
    uint32_t pid_ = 0;
};

}  // namespace sx::mem
