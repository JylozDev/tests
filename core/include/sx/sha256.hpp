#pragma once
// SHA-256 + HMAC-SHA256 (self-contained; bcrypt is present but the restore
// verifier must work identically on machines where FIPS policy blocks it).
#include <array>
#include <cstdint>
#include <string>
#include <string_view>
#include <vector>

#include "sx/result.hpp"

namespace sx {

class Sha256 {
public:
    Sha256();
    void Update(const void* data, size_t size);
    void Update(std::string_view text);
    std::array<uint8_t, 32> Finish();
    static std::array<uint8_t, 32> Digest(std::string_view text);

private:
    void Block(const uint8_t* chunk);
    uint32_t state_[8];
    uint64_t bitlen_ = 0;
    uint8_t buffer_[64];
    size_t bufferLen_ = 0;
    bool finished_ = false;
};

/** Hash a whole file in 1 MiB chunks. Fails with Code::Io on read error. */
struct FileHash {
    std::array<uint8_t, 32> digest{};
    uint64_t bytes = 0;
    std::string hex() const;
    bool operator==(const FileHash& other) const { return digest == other.digest; }
};
Result<FileHash> HashFile(const std::wstring& path);

}  // namespace sx
