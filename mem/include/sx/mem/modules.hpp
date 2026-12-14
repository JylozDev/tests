#pragma once
// Module enumeration through a Toolhelp32 snapshot: no game handle is consumed,
// so the feature process keeps exactly one handle on the game.
#include <windows.h>

#include <cstdint>
#include <string>
#include <vector>

#include "sx/result.hpp"

namespace sx::mem {

struct ModuleInfo {
    uintptr_t base = 0;
    size_t size = 0;          // derived from VirtualQueryEx on the caller's handle
    std::string name;         // UTF-8 leaf name
    std::wstring fullPath;
};

/** Snapshot modules of `pid`. Sizes need the game handle (pass nullptr for 0). */
Result<std::vector<ModuleInfo>> SnapshotModules(uint32_t pid, HANDLE gameHandle);

/** Base of the main image (first module) — UE uses it for GWorld resolution. */
Result<ModuleInfo> MainModule(uint32_t pid, HANDLE gameHandle);

}  // namespace sx::mem
