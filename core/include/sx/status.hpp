#pragma once
// Live session state rendered by the UI status pill and returned over IPC.
#include <atomic>
#include <cstdint>
#include <mutex>
#include <string>

#include "sx/proto/messages.hpp"

namespace sx {

enum class EmulationState { Stock, Arming, Armed, Degraded };

const char* EmulationStateName(EmulationState state) noexcept;

class SessionStatus {
public:
    void MarkArmed();
    void MarkStock();
    void MarkDegraded(std::string reason);

    void SetGamePid(uint32_t pid) noexcept { gamePid_ = pid; }
    void SetBuildHash(std::string hash);
    void SetBuildKnown(bool known) noexcept { buildKnown_ = known; }
    void SetHandleCount(uint32_t count) noexcept { handleCount_ = count; }
    void CountProbe() noexcept { ++probeCount_; }

    msg::StatusSnapshot Snapshot() const;

private:
    std::atomic<bool> armed_{false};
    std::atomic<bool> emulationOk_{false};
    std::atomic<uint64_t> startedTicks_{0};
    std::atomic<uint64_t> probeCount_{0};
    std::atomic<uint32_t> gamePid_{0};
    std::atomic<uint32_t> handleCount_{0};
    std::atomic<bool> buildKnown_{false};
    mutable std::mutex mutex_;
    EmulationState state_ = EmulationState::Stock;
    std::string degradedReason_;
    std::string buildHash_;
};

SessionStatus& GlobalStatus();

}  // namespace sx
