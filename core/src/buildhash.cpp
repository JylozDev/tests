#include "sx/buildhash.hpp"

#include <cstring>
#include <vector>

#include "sx/sha256.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {
namespace {

struct PeHeader {
    uint16_t machine = 0;
    uint32_t timestamp = 0;
    uint32_t sizeOfImage = 0;
};

bool ParseHeader(const std::vector<uint8_t>& head, PeHeader& out) {
    if (head.size() < 0x40) return false;
    if (head[0] != 'M' || head[1] != 'Z') return false;
    if (head.size() < 0x40 + 4) return false;
    uint32_t peOffset = 0;
    std::memcpy(&peOffset, head.data() + 0x3C, sizeof(peOffset));
    if (static_cast<size_t>(peOffset) + 24 > head.size()) return false;
    if (std::memcmp(head.data() + peOffset, "PE\0\0", 4) != 0) return false;
    const size_t coff = peOffset + 4;
    std::memcpy(&out.machine, head.data() + coff, sizeof(out.machine));
    std::memcpy(&out.timestamp, head.data() + coff + 4, sizeof(out.timestamp));
    const size_t optional = coff + 20;
    if (optional + 56 > head.size()) return false;
    std::memcpy(&out.sizeOfImage, head.data() + optional + 56, sizeof(out.sizeOfImage));
    return out.machine != 0;
}

}  // namespace

std::string BuildFingerprint::packKey() const {
    return headerHash + "-" + std::to_string(fileSize) + "-" + std::to_string(timestamp);
}

Result<BuildFingerprint> FingerprintBuild(const std::wstring& exePath) {
    UniqueHandle file(::CreateFileW(LongPath(exePath).c_str(), GENERIC_READ,
                                    FILE_SHARE_READ | FILE_SHARE_WRITE | FILE_SHARE_DELETE, nullptr,
                                    OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr),
                      HandleCloser{});
    if (!file) return SX_WINFAIL("CreateFile(exe header)");

    LARGE_INTEGER size{};
    if (!::GetFileSizeEx(file.get(), &size)) return SX_WINFAIL("GetFileSizeEx");

    std::vector<uint8_t> head(kHeaderWindow);
    DWORD got = 0;
    if (!::ReadFile(file.get(), head.data(), static_cast<DWORD>(head.size()), &got, nullptr)) {
        return SX_WINFAIL("ReadFile(exe header)");
    }
    head.resize(got);

    PeHeader pe;
    if (!ParseHeader(head, pe)) {
        return Fail(Code::ShapeChanged, "not a PE image", ToUtf8(exePath));
    }
    if (pe.machine != 0x8664) {
        return Fail(Code::ShapeChanged, "unexpected machine type (want x64)", ToUtf8(exePath));
    }

    BuildFingerprint fingerprint;
    fingerprint.timestamp = pe.timestamp;
    fingerprint.sizeOfImage = pe.sizeOfImage;
    fingerprint.machine = pe.machine;
    fingerprint.fileSize = static_cast<uint64_t>(size.QuadPart);
    fingerprint.headerHash = HexEncode(Sha256::Digest(std::string_view(
        reinterpret_cast<const char*>(head.data()), head.size())).data(), 8);

    auto full = HashFile(exePath);
    if (!full.ok()) return full.status();
    fingerprint.fileHash = full.value().hex();
    return fingerprint;
}

bool IsPackKey(std::string_view key) {
    auto parts = SplitView(key, '-');
    if (parts.size() != 3) return false;
    if (parts[0].size() != 16) return false;
    std::vector<uint8_t> scratch;
    if (!HexDecode(parts[0], scratch)) return false;
    for (size_t i = 1; i < 3; ++i) {
        if (parts[i].empty()) return false;
        for (char c : parts[i]) {
            if (c < '0' || c > '9') return false;
        }
    }
    return true;
}

}  // namespace sx
