#pragma once
// Typed protocol messages. Schema mirrors /proto/sx.proto field-for-field.
#include <cstdint>
#include <string>
#include <vector>

#include "sx/proto/wire.hpp"
#include "sx/result.hpp"

namespace sx::msg {

enum class FrameType : uint16_t {
    Invalid = 0,
    Hello = 1,
    HelloAck = 2,
    Ping = 3,
    Pong = 4,
    ResolveRequest = 5,
    ResolveResult = 6,
    LaunchRequest = 7,
    LaunchResult = 8,
    Probe = 9,
    LogEvent = 10,
    StatusRequest = 11,
    StatusSnapshot = 12,
    Shutdown = 13,
    Subscribe = 14,
};

const char* FrameTypeName(FrameType type) noexcept;

struct Frame {
    FrameType type = FrameType::Invalid;
    uint64_t seq = 0;
    uint64_t replyTo = 0;
    std::vector<uint8_t> payload;
    uint32_t errorCode = 0;
    std::string errorText;
};

struct Hello {
    std::string client;
    std::string clientVersion;
    uint32_t protocol = 1;
};
struct HelloAck {
    std::string serverVersion;
    std::string sessionId;
    std::string pipeName;
};
struct Ping { uint64_t nonce = 0; };
struct Pong { uint64_t nonce = 0; };

struct ResolveRequest {
    uint32_t appId = 4262460;
    std::string steamRootOverride;   // for fixtures/self-test
};
struct ResolveResult {
    std::string gameDir;
    std::string shippingExe;
    std::string eacDir;
    std::string buildHash;
    std::string packKey;
    bool packFound = false;
    std::string manifestPath;
    std::string installdir;
    std::vector<std::string> shapeNotes;
    std::string profile;
    std::string eacProductId;
    std::string eosSdk;
};
struct LaunchRequest {
    uint32_t appId = 4262460;
    std::string extraArgs;
    bool surrogateWait = false;
};
struct LaunchResult {
    uint32_t pid = 0;
    std::string startedUtc;
    std::string exePath;
};

enum class ProbeKind : uint16_t {
    Pipe = 1, Launch = 2, Resolve = 3, Handshake = 4, Auth = 5, Service = 6, Registry = 7, Feature = 8,
};
enum class ProbeLevel : uint16_t { Info = 0, Warn = 1, Error = 2, Denied = 3 };

struct Probe {
    ProbeKind kind = ProbeKind::Pipe;
    ProbeLevel level = ProbeLevel::Info;
    std::string source;    // caller module (e.g. EasyAntiCheat_EOS.exe)
    std::string symbol;    // intercepted API / probe name
    std::string detail;    // arguments, truncated
    std::string returned;  // value handed back
    bool ok = true;
    uint64_t monotonicUs = 0;
};
struct LogEvent { uint16_t level = 2; std::string tag; std::string message; };
struct StatusRequest { std::string reserved; };
struct StatusSnapshot {
    bool armed = false;
    bool emulationOk = false;
    std::string emulationState;   // ARMED / STOCK / DEGRADED
    uint64_t uptimeSeconds = 0;
    uint64_t probeCount = 0;
    uint32_t gamePid = 0;
    std::string buildHash;
    uint32_t handleCount = 0;
    bool buildKnown = false;
};
struct Shutdown { std::string reason; };

// -- payload codecs (encode into a fresh Writer) ------------------------------
void Encode(const Hello& m, wire::Writer& w);
void Encode(const HelloAck& m, wire::Writer& w);
void Encode(const Ping& m, wire::Writer& w);
void Encode(const Pong& m, wire::Writer& w);
void Encode(const ResolveRequest& m, wire::Writer& w);
void Encode(const ResolveResult& m, wire::Writer& w);
void Encode(const LaunchRequest& m, wire::Writer& w);
void Encode(const LaunchResult& m, wire::Writer& w);
void Encode(const Probe& m, wire::Writer& w);
void Encode(const LogEvent& m, wire::Writer& w);
void Encode(const StatusRequest& m, wire::Writer& w);
void Encode(const StatusSnapshot& m, wire::Writer& w);
void Encode(const Shutdown& m, wire::Writer& w);

bool Decode(std::span<const uint8_t> in, Hello& out);
bool Decode(std::span<const uint8_t> in, HelloAck& out);
bool Decode(std::span<const uint8_t> in, Ping& out);
bool Decode(std::span<const uint8_t> in, Pong& out);
bool Decode(std::span<const uint8_t> in, ResolveRequest& out);
bool Decode(std::span<const uint8_t> in, ResolveResult& out);
bool Decode(std::span<const uint8_t> in, LaunchRequest& out);
bool Decode(std::span<const uint8_t> in, LaunchResult& out);
bool Decode(std::span<const uint8_t> in, Probe& out);
bool Decode(std::span<const uint8_t> in, LogEvent& out);
bool Decode(std::span<const uint8_t> in, StatusRequest& out);
bool Decode(std::span<const uint8_t> in, StatusSnapshot& out);
bool Decode(std::span<const uint8_t> in, Shutdown& out);

/** Builds a frame: payload is encoded from `m` into field 4. */
template <typename T>
Frame Make(FrameType type, uint64_t seq, const T& message, uint64_t replyTo = 0) {
    wire::Writer inner;
    Encode(message, inner);
    Frame frame;
    frame.type = type;
    frame.seq = seq;
    frame.replyTo = replyTo;
    frame.payload = inner.Take();
    return frame;
}

Result<std::vector<uint8_t>> EncodeFrame(const Frame& frame);
Result<Frame> DecodeFrame(std::span<const uint8_t> bytes);

}  // namespace sx::msg
