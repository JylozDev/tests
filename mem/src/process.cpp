#include "sx/mem/process.hpp"

#include <tlhelp32.h>

#include <cstring>

#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx::mem {
namespace {

struct Snapshot {
    HANDLE handle = INVALID_HANDLE_VALUE;
    ~Snapshot() {
        if (handle != INVALID_HANDLE_VALUE) ::CloseHandle(handle);
    }
};

}  // namespace

GameProcess::~GameProcess() { Close(); }

GameProcess::GameProcess(GameProcess&& other) noexcept : handle_(other.handle_), pid_(other.pid_) {
    other.handle_ = nullptr;
    other.pid_ = 0;
}

GameProcess& GameProcess::operator=(GameProcess&& other) noexcept {
    if (this != &other) {
        Close();
        handle_ = other.handle_;
        pid_ = other.pid_;
        other.handle_ = nullptr;
        other.pid_ = 0;
    }
    return *this;
}

void GameProcess::Close() {
    if (handle_) ::CloseHandle(handle_);
    handle_ = nullptr;
    pid_ = 0;
}

Status GameProcess::Open(uint32_t pid) {
    Close();
    if (pid == 0) return Fail(Code::InvalidArgument, "pid 0");

    HANDLE handle = ::OpenProcess(kGameAccess, FALSE, pid);
    if (!handle) {
        const DWORD firstError = ::GetLastError();
        // Protected builds can refuse VM_OPERATION: degrade the mask, never reopen later.
        handle = ::OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_VM_READ, FALSE, pid);
        if (!handle) return SX_WINFAIL_ERR("OpenProcess", firstError);
    }
    handle_ = handle;
    pid_ = pid;
    return {};
}

Status GameProcess::OpenByName(const std::wstring& exeName) {
    auto pids = FindProcessesByName(exeName);
    if (!pids.ok()) return pids.status();
    if (pids.value().empty()) return Fail(Code::NotFound, "process not running: " + ToUtf8(exeName));
    if (pids.value().size() > 1) return Fail(Code::AlreadyExists, "multiple sessions running");
    return Open(pids.value().front());
}

Result<std::wstring> GameProcess::ImagePath() const {
    if (!handle_) return Fail(Code::NotFound, "no handle");
    std::wstring buffer(1024, L'\0');
    DWORD size = static_cast<DWORD>(buffer.size());
    if (!::QueryFullProcessImageNameW(handle_, 0, buffer.data(), &size)) {
        return SX_WINFAIL("QueryFullProcessImageName");
    }
    buffer.resize(size);
    return buffer;
}


Result<RegionInfo> GameProcess::QueryRegion(uintptr_t address) const {
    if (!handle_) return Fail(Code::NotFound, "no handle");
    MEMORY_BASIC_INFORMATION info{};
    if (::VirtualQueryEx(handle_, reinterpret_cast<LPCVOID>(address), &info, sizeof(info)) == 0) {
        return SX_WINFAIL("VirtualQueryEx");
    }
    RegionInfo region;
    region.base = reinterpret_cast<uintptr_t>(info.BaseAddress);
    region.size = info.RegionSize;
    region.protect = info.Protect;
    region.state = info.State;
    region.type = info.Type;
    return region;
}

Result<std::vector<ReadResult>> GameProcess::ReadBatch(const std::vector<ReadRequest>& requests) const {
    if (!handle_) return Fail(Code::NotFound, "no handle");
    std::vector<ReadResult> results;
    results.reserve(requests.size());
    for (const auto& request : requests) {
        ReadResult result;
        result.address = request.address;
        if (request.size == 0) {
            result.ok = true;
            results.push_back(std::move(result));
            continue;
        }
        result.bytes.resize(request.size);
        SIZE_T got = 0;
        if (::ReadProcessMemory(handle_, reinterpret_cast<LPCVOID>(request.address),
                                result.bytes.data(), request.size, &got)) {
            result.ok = true;
        } else {
            result.error = ::GetLastError();
            result.bytes.clear();
        }
        results.push_back(std::move(result));
    }
    return results;
}

Result<std::vector<uint8_t>> GameProcess::Read(uintptr_t address, size_t size) const {
    auto batch = ReadBatch({ReadRequest{address, size}});
    if (!batch.ok()) return batch.status();
    const ReadResult& first = batch.value().front();
    if (!first.ok) return SX_WINFAIL_ERR("ReadProcessMemory", first.error);
    return first.bytes;
}

Status GameProcess::Write(uintptr_t address, std::span<const uint8_t> bytes) const {
    if (!handle_) return Fail(Code::NotFound, "no handle");
    SIZE_T written = 0;
    if (!::WriteProcessMemory(handle_, reinterpret_cast<LPVOID>(address), bytes.data(), bytes.size(),
                              &written) ||
        written != bytes.size()) {
        return SX_WINFAIL("WriteProcessMemory");
    }
    return {};
}

bool GameProcess::Alive(uint32_t timeoutMs) const {
    if (!handle_) return false;
    return ::WaitForSingleObject(handle_, timeoutMs) == WAIT_TIMEOUT;
}

Result<std::wstring> GameProcess::ModuleForAddress(uintptr_t address) const {
    Snapshot snapshot{::CreateToolhelp32Snapshot(TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32, pid_)};
    if (snapshot.handle == INVALID_HANDLE_VALUE) return SX_WINFAIL("CreateToolhelp32Snapshot");

    MODULEENTRY32W entry{};
    entry.dwSize = sizeof(entry);
    if (!::Module32FirstW(snapshot.handle, &entry)) return SX_WINFAIL("Module32First");
    do {
        const uintptr_t base = reinterpret_cast<uintptr_t>(entry.modBaseAddr);
        if (address >= base && address < base + entry.modBaseSize) return std::wstring(entry.szModule);
    } while (::Module32NextW(snapshot.handle, &entry));
    return Fail(Code::NotFound, "address outside every module");
}

Result<std::vector<uint32_t>> GameProcess::FindProcessesByName(const std::wstring& exeName) {
    Snapshot snapshot{::CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0)};
    if (snapshot.handle == INVALID_HANDLE_VALUE) {
        return SX_WINFAIL("CreateToolhelp32Snapshot(process)");
    }
    const std::string wanted = ToLowerAscii(ToUtf8(exeName));
    std::vector<uint32_t> pids;
    PROCESSENTRY32W entry{};
    entry.dwSize = sizeof(entry);
    if (!::Process32FirstW(snapshot.handle, &entry)) return SX_WINFAIL("Process32First");
    do {
        if (ToLowerAscii(ToUtf8(entry.szExeFile)) == wanted) pids.push_back(entry.th32ProcessID);
    } while (::Process32NextW(snapshot.handle, &entry));
    return pids;
}

}  // namespace sx::mem
