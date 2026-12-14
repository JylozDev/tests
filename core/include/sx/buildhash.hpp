#pragma once
// Build identity. The shipping exe is fingerprinted from its PE header window
// (plus a full-file hash) so a patch produces a *new* key instead of silently
// reusing stale offsets.
#include <cstdint>
#include <string>

#include "sx/result.hpp"

namespace sx {

struct BuildFingerprint {
    std::string headerHash;   // 16 hex chars, SHA-256 over the header window
    std::string fileHash;     // full-file SHA-256 hex (restore proof + pack key)
    uint64_t fileSize = 0;
    uint32_t timestamp = 0;   // TimeDateStamp from the optional header
    uint16_t machine = 0;
    uint32_t sizeOfImage = 0;

    /** "<headerHash>-<size>-<timestamp>" — the data-pack key. */
    std::string packKey() const;
};

/** Header window: DOS header .. end of section table (bounded, read once). */
constexpr size_t kHeaderWindow = 0x400;

Result<BuildFingerprint> FingerprintBuild(const std::wstring& exePath);

/** Validates a pack key's shape without touching disk. */
bool IsPackKey(std::string_view key);

}  // namespace sx
