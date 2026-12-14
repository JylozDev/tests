#include "sx/proto/wire.hpp"

namespace sx::wire {

void Writer::RawVarint(uint64_t value) {
    while (value >= 0x80) {
        buffer_.push_back(static_cast<uint8_t>((value & 0x7F) | 0x80));
        value >>= 7;
    }
    buffer_.push_back(static_cast<uint8_t>(value));
}

void Writer::Tag(uint32_t field, WireType type) {
    RawVarint((static_cast<uint64_t>(field) << 3) | static_cast<uint64_t>(type));
}

void Writer::VarintField(uint32_t field, uint64_t value) {
    Tag(field, Varint);
    RawVarint(value);
}

void Writer::Int32Field(uint32_t field, int32_t value) {
    // proto int32 negatives are sign-extended to 64 bits on the wire.
    VarintField(field, static_cast<uint64_t>(static_cast<int64_t>(value)));
}

void Writer::BoolField(uint32_t field, bool value) { VarintField(field, value ? 1 : 0); }

void Writer::StringField(uint32_t field, std::string_view value) {
    BytesField(field, std::span<const uint8_t>(reinterpret_cast<const uint8_t*>(value.data()),
                                               value.size()));
}

void Writer::BytesField(uint32_t field, std::span<const uint8_t> value) {
    Tag(field, Len);
    RawVarint(value.size());
    buffer_.insert(buffer_.end(), value.begin(), value.end());
}

void Writer::MessageField(uint32_t field, const Writer& nested) {
    BytesField(field, nested.buffer());
}

std::vector<uint8_t> Writer::Take() { return std::move(buffer_); }

bool ReadVarintAt(std::span<const uint8_t> data, size_t& pos, uint64_t& value) {
    value = 0;
    int shift = 0;
    while (pos < data.size() && shift <= 63) {
        const uint8_t byte = data[pos++];
        value |= static_cast<uint64_t>(byte & 0x7F) << shift;
        if ((byte & 0x80) == 0) return true;
        shift += 7;
    }
    return false;
}

bool Reader::ReadVarint(uint64_t& value) {
    if (!ReadVarintAt(data_, pos_, value)) {
        failed_ = true;
        return false;
    }
    return true;
}

bool Reader::Next(Field& field) {
    if (failed_ || pos_ >= data_.size()) return false;

    uint64_t tag = 0;
    if (!ReadVarint(tag)) return false;
    field = Field{};
    field.number = static_cast<uint32_t>(tag >> 3);
    field.type = static_cast<WireType>(tag & 0x7);
    if (field.number == 0) {
        failed_ = true;
        return false;
    }

    switch (field.type) {
        case Varint:
            if (!ReadVarint(field.varint)) return false;
            return true;
        case Fixed64:
            if (pos_ + 8 > data_.size()) { failed_ = true; return false; }
            pos_ += 8;
            return true;
        case Len: {
            uint64_t length = 0;
            if (!ReadVarint(length)) return false;
            if (length > data_.size() - pos_) { failed_ = true; return false; }
            field.bytes = data_.subspan(pos_, static_cast<size_t>(length));
            pos_ += static_cast<size_t>(length);
            return true;
        }
        case Fixed32:
            if (pos_ + 4 > data_.size()) { failed_ = true; return false; }
            pos_ += 4;
            return true;
        default:
            failed_ = true;
            return false;
    }
}

}  // namespace sx::wire
