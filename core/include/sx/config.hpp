#pragma once
// Typed settings on top of IStore, with defaults that are safe for a first run
// (every feature OFF, GREEN tier only).
#include <cstdint>
#include <memory>
#include <string>

#include "sx/result.hpp"
#include "sx/store.hpp"

namespace sx {

enum class RiskTier : uint8_t { Green = 0, Amber = 1, Red = 2 };
const char* RiskTierName(RiskTier tier) noexcept;

struct Settings {
    std::string steamRoot;            // empty: derived from registry/vdf
    std::string gameExeOverride;      // empty: derived from manifest
    std::string trustedBuildHash;     // last successfully armed build
    std::string overlayHotkey = "INSERT";
    int overlayToggleVk = 0x2D;       // VK_INSERT
    int overlayFps = 60;
    bool overlayEnabled = false;
    bool espEnabled = false;
    float espDistanceFade = 250.0f;
    RiskTier maxEnabledTier = RiskTier::Green;
    bool armed = false;
    uint32_t scanTickMs = 16;         // fixed tick, single scan thread
    std::string offsetFeedUrl;

    static Settings Defaults();
};

struct SettingsStore {
    SettingsStore(std::unique_ptr<IStore> store, Settings settings)
        : store_(std::move(store)), settings_(settings) {}

    Settings& get() noexcept { return settings_; }
    const Settings& get() const noexcept { return settings_; }
    Status Save();
    IStore& store() noexcept { return *store_; }

private:
    std::unique_ptr<IStore> store_;
    Settings settings_;
};

/** Loads (and persists defaults for) the settings file under the state dir. */
Result<std::unique_ptr<SettingsStore>> OpenSettings();

}  // namespace sx
