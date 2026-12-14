#include "sx/status.hpp"

#include <windows.h>

namespace sx {

const char* EmulationStateName(EmulationState state) noexcept {
    switch (state) {
        case EmulationState::Stock: return "STOCK";
        case EmulationState::Arming: return "ARMING";
        case EmulationState::Armed: return "ARMED";
        case EmulationState::Degraded: return "DEGRADED";
    }
    return "?";
}

void SessionStatus::MarkArmed() {
    std::lock_guard lock(mutex_);
    state_ = EmulationState::Armed;
    armed_ = true;
    emulationOk_ = true;
    startedTicks_ = ::GetTickCount64();
    degradedReason_.clear();
}

void SessionStatus::MarkStock() {
    std::lock_guard lock(mutex_);
    state_ = EmulationState::Stock;
    armed_ = false;
    emulationOk_ = false;
    startedTicks_ = 0;
    degradedReason_.clear();
}

void SessionStatus::MarkDegraded(std::string reason) {
    std::lock_guard lock(mutex_);
    state_ = EmulationState::Degraded;
    emulationOk_ = false;
    degradedReason_ = std::move(reason);
}

void SessionStatus::SetBuildHash(std::string hash) {
    std::lock_guard lock(mutex_);
    buildHash_ = std::move(hash);
}

msg::StatusSnapshot SessionStatus::Snapshot() const {
    msg::StatusSnapshot snapshot;
    {
        std::lock_guard lock(mutex_);
        snapshot.emulationState = EmulationStateName(state_);
        snapshot.buildHash = buildHash_;
        snapshot.emulationOk = emulationOk_;
    }
    snapshot.armed = armed_;
    snapshot.probeCount = probeCount_;
    snapshot.gamePid = gamePid_;
    snapshot.handleCount = handleCount_;
    snapshot.buildKnown = buildKnown_;
    const uint64_t started = startedTicks_;
    snapshot.uptimeSeconds = started ? (::GetTickCount64() - started) / 1000 : 0;
    return snapshot;
}

SessionStatus& GlobalStatus() {
    static SessionStatus status;
    return status;
}

}  // namespace sx
