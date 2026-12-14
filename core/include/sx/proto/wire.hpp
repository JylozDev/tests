#pragma once
// Protobuf *wire format* codec (proto2/3 subset), hand-written so the build has
// no protoc dependency. .proto files in /proto document the schema and are
// byte-compatible: either side can be swapped to an official protobuf runtime
// without touching the pipe framing.
//
// Framing on the pipe: u32 little-endian length, then the encoded sx.Frame.
#include <cstdint>
#include <optional>
#include <span>
#include <string>
#include <string_view>
#include <vector>

#include "sx/result.hpp"

namespace sx::wire {

enum WireType : uint8_t { Varint = 0, Fixed64 = 1, Len = 2, Fixed32 = 5 };

constexpr size_t kMaxFrameBytes = 1u << 20;  // 1 MiB hard cap per frame

class Writer {
public:
    void VarintField(uint32_t field, uint64_t value);
    void Int32Field(uint32_t field, int32_t value);
    void BoolField(uint32_t field, bool value);
    void StringField(uint32_t field, std::string_view value);
    void BytesField(uint32_t field, std::span<const uint8_t> value);
    /** Length-delimited sub-message built by a nested Writer. */
    void MessageField(uint32_t field, const Writer& nested);

    const std::vector<uint8_t>& buffer() const noexcept { return buffer_; }
    std::vector<uint8_t> Take();

private:
    void Tag(uint32_t field, WireType type);
    void RawVarint(uint64_t value);
    std::vector<uint8_t> buffer_;
};

struct Field {
    uint32_t number = 0;
    WireType type = Varint;
    uint64_t varint = 0;
    std::span<const uint8_t> bytes;
};

class Reader {
public:
    explicit Reader(std::span<const uint8_t> data) : data_(data) {}
    /** Advances to the next field; false at end or on truncation. */
    bool Next(Field& field);
    bool failed() const noexcept { return failed_; }
    size_t consumed() const noexcept { return pos_; }

    /** Typed convenience: base-128 varint with overflow detection. */
    bool ReadVarint(uint64_t& value);

private:
    std::span<const uint8_t> data_;
    size_t pos_ = 0;
    bool failed_ = false;
};

bool ReadVarintAt(std::span<const uint8_t> data, size_t& pos, uint64_t& value);

}  // namespace sx::wire
