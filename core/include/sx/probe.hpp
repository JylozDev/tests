#pragma once
// Probe console bus: every intercepted call lands here, is kept in a bounded
// ring for late-joining UI clients, and fanned out to live subscribers.
#include <cstdint>
#include <deque>
#include <functional>
#include <mutex>
#include <string>
#include <vector>

#include "sx/proto/messages.hpp"

namespace sx {

class ProbeBus {
public:
    using Sink = std::function<void(const msg::Probe&)>;

    void Publish(msg::Probe probe);
    /** Convenience with sensible defaults; fills monotonic timestamp. */
    void Emit(msg::ProbeKind kind, msg::ProbeLevel level, std::string source,
              std::string symbol, std::string detail, std::string returned, bool ok = true);

    size_t Subscribe(Sink sink);
    void Unsubscribe(size_t id);
    std::vector<msg::Probe> Backlog(size_t max = 200) const;
    uint64_t Count() const noexcept;

    void SetCapacity(size_t capacity);
    void Clear();

private:
    mutable std::mutex mutex_;
    std::deque<msg::Probe> ring_;
    std::vector<std::pair<size_t, Sink>> sinks_;
    size_t capacity_ = 500;
    size_t nextSink_ = 1;
    uint64_t count_ = 0;
};

ProbeBus& GlobalProbes();

/** Scoped timer: publishes elapsed microseconds on destruction. */
class ProbeScope {
public:
    ProbeScope(msg::ProbeKind kind, std::string source, std::string symbol, std::string detail);
    ~ProbeScope();
    void SetReturned(std::string text, bool ok);
    void Cancel() noexcept { cancelled_ = true; }

private:
    msg::Probe probe_;
    uint64_t startUs_;
    bool returnedSet_ = false;
    bool cancelled_ = false;
};

uint64_t MonotonicMicros() noexcept;

}  // namespace sx
