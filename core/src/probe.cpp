#include "sx/probe.hpp"

#include <windows.h>

#include <algorithm>
#include <utility>

namespace sx {
namespace {

LARGE_INTEGER Frequency() {
    static LARGE_INTEGER freq = [] {
        LARGE_INTEGER value{};
        ::QueryPerformanceFrequency(&value);
        return value;
    }();
    return freq;
}

}  // namespace

uint64_t MonotonicMicros() noexcept {
    LARGE_INTEGER now{};
    ::QueryPerformanceCounter(&now);
    const LARGE_INTEGER freq = Frequency();
    return freq.QuadPart ? static_cast<uint64_t>((now.QuadPart * 1'000'000) / freq.QuadPart) : 0;
}

void ProbeBus::Publish(msg::Probe probe) {
    std::vector<Sink> sinks;
    {
        std::lock_guard lock(mutex_);
        ++count_;
        ring_.push_back(probe);
        while (ring_.size() > capacity_) ring_.pop_front();
        sinks.reserve(sinks_.size());
        for (const auto& [_, sink] : sinks_) sinks.push_back(sink);
    }
    for (const auto& sink : sinks) {
        if (sink) sink(probe);
    }
}

void ProbeBus::Emit(msg::ProbeKind kind, msg::ProbeLevel level, std::string source,
                    std::string symbol, std::string detail, std::string returned, bool ok) {
    msg::Probe probe;
    probe.kind = kind;
    probe.level = level;
    probe.source = std::move(source);
    probe.symbol = std::move(symbol);
    probe.detail = std::move(detail);
    probe.returned = std::move(returned);
    probe.ok = ok;
    probe.monotonicUs = MonotonicMicros();
    Publish(std::move(probe));
}

size_t ProbeBus::Subscribe(Sink sink) {
    std::lock_guard lock(mutex_);
    const size_t id = nextSink_++;
    sinks_.emplace_back(id, std::move(sink));
    return id;
}

void ProbeBus::Unsubscribe(size_t id) {
    std::lock_guard lock(mutex_);
    std::erase_if(sinks_, [id](const auto& pair) { return pair.first == id; });
}

std::vector<msg::Probe> ProbeBus::Backlog(size_t max) const {
    std::lock_guard lock(mutex_);
    const size_t take = std::min(max, ring_.size());
    return std::vector<msg::Probe>(ring_.end() - static_cast<ptrdiff_t>(take), ring_.end());
}

uint64_t ProbeBus::Count() const noexcept {
    std::lock_guard lock(mutex_);
    return count_;
}

void ProbeBus::SetCapacity(size_t capacity) {
    std::lock_guard lock(mutex_);
    capacity_ = std::max<size_t>(capacity, 32);
    while (ring_.size() > capacity_) ring_.pop_front();
}

void ProbeBus::Clear() {
    std::lock_guard lock(mutex_);
    ring_.clear();
}

ProbeBus& GlobalProbes() {
    static ProbeBus bus;
    return bus;
}

ProbeScope::ProbeScope(msg::ProbeKind kind, std::string source, std::string symbol,
                       std::string detail)
    : startUs_(MonotonicMicros()) {
    probe_.kind = kind;
    probe_.source = std::move(source);
    probe_.symbol = std::move(symbol);
    probe_.detail = std::move(detail);
}

ProbeScope::~ProbeScope() {
    if (cancelled_) return;
    probe_.monotonicUs = startUs_;
    probe_.ok = returnedSet_;
    if (!returnedSet_) probe_.returned = "<abandoned>";
    probe_.detail += " [" + std::to_string(MonotonicMicros() - startUs_) + " us]";
    GlobalProbes().Publish(std::move(probe_));
}

void ProbeScope::SetReturned(std::string text, bool ok) {
    probe_.returned = std::move(text);
    probe_.ok = ok;
    returnedSet_ = true;
}

}  // namespace sx
