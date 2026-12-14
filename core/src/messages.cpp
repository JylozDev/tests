#include "sx/proto/messages.hpp"

#include <cstring>

namespace sx::msg {
namespace {

void PutStr(wire::Writer& w, uint32_t field, const std::string& value) {
    if (!value.empty()) w.StringField(field, value);
}

bool CopyStr(const wire::Field& field, std::string& out) {
    if (field.type != wire::Len) return false;
    out.assign(reinterpret_cast<const char*>(field.bytes.data()), field.bytes.size());
    return true;
}

}  // namespace

const char* FrameTypeName(FrameType type) noexcept {
    switch (type) {
        case FrameType::Invalid: return "Invalid";
        case FrameType::Hello: return "Hello";
        case FrameType::HelloAck: return "HelloAck";
        case FrameType::Ping: return "Ping";
        case FrameType::Pong: return "Pong";
        case FrameType::ResolveRequest: return "ResolveRequest";
        case FrameType::ResolveResult: return "ResolveResult";
        case FrameType::LaunchRequest: return "LaunchRequest";
        case FrameType::LaunchResult: return "LaunchResult";
        case FrameType::Probe: return "Probe";
        case FrameType::LogEvent: return "LogEvent";
        case FrameType::StatusRequest: return "StatusRequest";
        case FrameType::StatusSnapshot: return "StatusSnapshot";
        case FrameType::Shutdown: return "Shutdown";
        case FrameType::Subscribe: return "Subscribe";
    }
    return "?";
}

void Encode(const Hello& m, wire::Writer& w) {
    PutStr(w, 1, m.client);
    PutStr(w, 2, m.clientVersion);
    w.VarintField(3, m.protocol);
}
void Encode(const HelloAck& m, wire::Writer& w) {
    PutStr(w, 1, m.serverVersion);
    PutStr(w, 2, m.sessionId);
    PutStr(w, 3, m.pipeName);
}
void Encode(const Ping& m, wire::Writer& w) { w.VarintField(1, m.nonce); }
void Encode(const Pong& m, wire::Writer& w) { w.VarintField(1, m.nonce); }

void Encode(const ResolveRequest& m, wire::Writer& w) {
    w.VarintField(1, m.appId);
    PutStr(w, 2, m.steamRootOverride);
}
void Encode(const ResolveResult& m, wire::Writer& w) {
    PutStr(w, 1, m.gameDir);
    PutStr(w, 2, m.shippingExe);
    PutStr(w, 3, m.eacDir);
    PutStr(w, 4, m.buildHash);
    PutStr(w, 5, m.packKey);
    w.BoolField(6, m.packFound);
    PutStr(w, 7, m.manifestPath);
    PutStr(w, 8, m.installdir);
    for (const auto& note : m.shapeNotes) w.StringField(9, note);
    PutStr(w, 10, m.profile);
    PutStr(w, 11, m.eacProductId);
    PutStr(w, 12, m.eosSdk);
}

void Encode(const LaunchRequest& m, wire::Writer& w) {
    w.VarintField(1, m.appId);
    PutStr(w, 2, m.extraArgs);
    w.BoolField(3, m.surrogateWait);
}
void Encode(const LaunchResult& m, wire::Writer& w) {
    w.VarintField(1, m.pid);
    PutStr(w, 2, m.startedUtc);
    PutStr(w, 3, m.exePath);
}

void Encode(const Probe& m, wire::Writer& w) {
    w.VarintField(1, static_cast<uint16_t>(m.kind));
    w.VarintField(2, static_cast<uint16_t>(m.level));
    PutStr(w, 3, m.source);
    PutStr(w, 4, m.symbol);
    PutStr(w, 5, m.detail);
    PutStr(w, 6, m.returned);
    w.BoolField(7, m.ok);
    w.VarintField(8, m.monotonicUs);
}

void Encode(const LogEvent& m, wire::Writer& w) {
    w.VarintField(1, m.level);
    PutStr(w, 2, m.tag);
    PutStr(w, 3, m.message);
}

void Encode(const StatusRequest& m, wire::Writer& w) { PutStr(w, 1, m.reserved); }
void Encode(const StatusSnapshot& m, wire::Writer& w) {
    w.BoolField(1, m.armed);
    w.BoolField(2, m.emulationOk);
    PutStr(w, 3, m.emulationState);
    w.VarintField(4, m.uptimeSeconds);
    w.VarintField(5, m.probeCount);
    w.VarintField(6, m.gamePid);
    PutStr(w, 7, m.buildHash);
    w.VarintField(8, m.handleCount);
    w.BoolField(9, m.buildKnown);
}
void Encode(const Shutdown& m, wire::Writer& w) { PutStr(w, 1, m.reason); }


bool Decode(std::span<const uint8_t> in, Hello& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: CopyStr(f, out.client); break;
            case 2: CopyStr(f, out.clientVersion); break;
            case 3: out.protocol = static_cast<uint32_t>(f.varint); break;
            default: break;
        }
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, HelloAck& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: CopyStr(f, out.serverVersion); break;
            case 2: CopyStr(f, out.sessionId); break;
            case 3: CopyStr(f, out.pipeName); break;
            default: break;
        }
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, Ping& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        if (f.number == 1) out.nonce = f.varint;
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, Pong& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        if (f.number == 1) out.nonce = f.varint;
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, ResolveRequest& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: out.appId = static_cast<uint32_t>(f.varint); break;
            case 2: CopyStr(f, out.steamRootOverride); break;
            default: break;
        }
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, ResolveResult& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: CopyStr(f, out.gameDir); break;
            case 2: CopyStr(f, out.shippingExe); break;
            case 3: CopyStr(f, out.eacDir); break;
            case 4: CopyStr(f, out.buildHash); break;
            case 5: CopyStr(f, out.packKey); break;
            case 6: out.packFound = f.varint != 0; break;
            case 7: CopyStr(f, out.manifestPath); break;
            case 8: CopyStr(f, out.installdir); break;
            case 9: {
                std::string note;
                if (CopyStr(f, note)) out.shapeNotes.push_back(std::move(note));
                break;
            }
            case 10: CopyStr(f, out.profile); break;
            case 11: CopyStr(f, out.eacProductId); break;
            case 12: CopyStr(f, out.eosSdk); break;
            default: break;
        }
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, LaunchRequest& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: out.appId = static_cast<uint32_t>(f.varint); break;
            case 2: CopyStr(f, out.extraArgs); break;
            case 3: out.surrogateWait = f.varint != 0; break;
            default: break;
        }
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, LaunchResult& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: out.pid = static_cast<uint32_t>(f.varint); break;
            case 2: CopyStr(f, out.startedUtc); break;
            case 3: CopyStr(f, out.exePath); break;
            default: break;
        }
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, Probe& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: out.kind = static_cast<ProbeKind>(f.varint); break;
            case 2: out.level = static_cast<ProbeLevel>(f.varint); break;
            case 3: CopyStr(f, out.source); break;
            case 4: CopyStr(f, out.symbol); break;
            case 5: CopyStr(f, out.detail); break;
            case 6: CopyStr(f, out.returned); break;
            case 7: out.ok = f.varint != 0; break;
            case 8: out.monotonicUs = f.varint; break;
            default: break;
        }
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, LogEvent& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: out.level = static_cast<uint16_t>(f.varint); break;
            case 2: CopyStr(f, out.tag); break;
            case 3: CopyStr(f, out.message); break;
            default: break;
        }
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, StatusRequest& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        if (f.number == 1) CopyStr(f, out.reserved);
    }
    return !r.failed();
}
bool Decode(std::span<const uint8_t> in, StatusSnapshot& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1: out.armed = f.varint != 0; break;
            case 2: out.emulationOk = f.varint != 0; break;
            case 3: CopyStr(f, out.emulationState); break;
            case 4: out.uptimeSeconds = f.varint; break;
            case 5: out.probeCount = f.varint; break;
            case 6: out.gamePid = static_cast<uint32_t>(f.varint); break;
            case 7: CopyStr(f, out.buildHash); break;
            case 8: out.handleCount = static_cast<uint32_t>(f.varint); break;
            case 9: out.buildKnown = f.varint != 0; break;
            default: break;
        }
    }
    return !r.failed();
}

Result<std::vector<uint8_t>> EncodeFrame(const Frame& frame) {
    wire::Writer w;
    w.VarintField(1, static_cast<uint16_t>(frame.type));
    w.VarintField(2, frame.seq);
    if (frame.replyTo) w.VarintField(3, frame.replyTo);
    if (!frame.payload.empty()) w.BytesField(4, frame.payload);
    if (frame.errorCode) w.VarintField(5, frame.errorCode);
    if (!frame.errorText.empty()) w.StringField(6, frame.errorText);

    auto bytes = w.Take();
    if (bytes.size() > wire::kMaxFrameBytes) {
        return Fail(Code::ProtocolViolation, "frame exceeds cap");
    }
    return bytes;
}

Result<Frame> DecodeFrame(std::span<const uint8_t> bytes) {
    if (bytes.size() > wire::kMaxFrameBytes) {
        return Fail(Code::ProtocolViolation, "frame exceeds cap");
    }
    Frame frame;
    bool haveType = false;
    wire::Reader r(bytes);
    wire::Field f;
    while (r.Next(f)) {
        switch (f.number) {
            case 1:
                frame.type = static_cast<FrameType>(f.varint);
                haveType = true;
                break;
            case 2: frame.seq = f.varint; break;
            case 3: frame.replyTo = f.varint; break;
            case 4: frame.payload.assign(f.bytes.begin(), f.bytes.end()); break;
            case 5: frame.errorCode = static_cast<uint32_t>(f.varint); break;
            case 6: CopyStr(f, frame.errorText); break;
            default: break;
        }
    }
    if (r.failed()) return Fail(Code::ProtocolViolation, "truncated frame");
    if (!haveType || frame.type == FrameType::Invalid) {
        return Fail(Code::ProtocolViolation, "missing frame type");
    }
    return frame;
}

bool Decode(std::span<const uint8_t> in, Shutdown& out) {
    wire::Reader r(in);
    wire::Field f;
    while (r.Next(f)) {
        if (f.number == 1) CopyStr(f, out.reason);
    }
    return !r.failed();
}

}  // namespace sx::msg
