#include "sx/config.hpp"

#include <cstdlib>
#include <memory>

#include "sx/log.hpp"
#include "sx/paths.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {
namespace {

constexpr const char* kSection = "settings";

int ParseInt(const std::string& text, int fallback) {
    if (text.empty()) return fallback;
    char* end = nullptr;
    const long value = std::strtol(text.c_str(), &end, 10);
    return (end && *end == '\0') ? static_cast<int>(value) : fallback;
}

float ParseFloat(const std::string& text, float fallback) {
    if (text.empty()) return fallback;
    char* end = nullptr;
    const float value = std::strtof(text.c_str(), &end);
    return (end && *end == '\0') ? value : fallback;
}

void Store(SettingsStore& store, const char* key, const std::string& value) {
    store.store().Set(kSection, key, value);
}

std::string Read(const IStore& store, const char* key, const std::string& fallback) {
    auto value = store.Get(kSection, key);
    return value.ok() ? value.value() : fallback;
}

bool ReadBool(const IStore& store, const char* key, bool fallback) {
    return ParseInt(Read(store, key, fallback ? "1" : "0"), fallback ? 1 : 0) != 0;
}

}  // namespace

Settings Settings::Defaults() { return Settings{}; }

const char* RiskTierName(RiskTier tier) noexcept {
    switch (tier) {
        case RiskTier::Green: return "GREEN";
        case RiskTier::Amber: return "AMBER";
        case RiskTier::Red: return "RED";
    }
    return "?";
}

Status SettingsStore::Save() {
    const auto& s = settings_;
    Store(*this, "steam_root", s.steamRoot);
    Store(*this, "game_exe_override", s.gameExeOverride);
    Store(*this, "trusted_build_hash", s.trustedBuildHash);
    Store(*this, "overlay_hotkey", s.overlayHotkey);
    Store(*this, "overlay_toggle_vk", std::to_string(s.overlayToggleVk));
    Store(*this, "overlay_fps", std::to_string(s.overlayFps));
    Store(*this, "overlay_enabled", s.overlayEnabled ? "1" : "0");
    Store(*this, "esp_enabled", s.espEnabled ? "1" : "0");
    Store(*this, "esp_distance_fade", std::to_string(s.espDistanceFade));
    Store(*this, "max_enabled_tier", std::to_string(static_cast<int>(s.maxEnabledTier)));
    Store(*this, "armed", s.armed ? "1" : "0");
    Store(*this, "scan_tick_ms", std::to_string(s.scanTickMs));
    Store(*this, "offset_feed_url", s.offsetFeedUrl);
    return store_->Save();
}

Result<std::unique_ptr<SettingsStore>> OpenSettings() {
    auto dirs = EnsureDirs();
    if (!dirs.ok()) return dirs.status();
    const std::wstring path = JoinPath(dirs.value().state, L"settings.ini");

    auto store = IniStore::Load(path);
    if (!store.ok()) return store.status();

    Settings settings = Settings::Defaults();
    const IStore& reader = store.value();
    settings.steamRoot = Read(reader, "steam_root", settings.steamRoot);
    settings.gameExeOverride = Read(reader, "game_exe_override", settings.gameExeOverride);
    settings.trustedBuildHash = Read(reader, "trusted_build_hash", settings.trustedBuildHash);
    settings.overlayHotkey = Read(reader, "overlay_hotkey", settings.overlayHotkey);
    settings.overlayToggleVk = ParseInt(Read(reader, "overlay_toggle_vk", "45"), settings.overlayToggleVk);
    settings.overlayFps = ParseInt(Read(reader, "overlay_fps", "60"), settings.overlayFps);
    settings.overlayEnabled = ReadBool(reader, "overlay_enabled", settings.overlayEnabled);
    settings.espEnabled = ReadBool(reader, "esp_enabled", settings.espEnabled);
    settings.espDistanceFade = ParseFloat(Read(reader, "esp_distance_fade", "250"), settings.espDistanceFade);
    settings.maxEnabledTier =
        static_cast<RiskTier>(ParseInt(Read(reader, "max_enabled_tier", "0"), 0));
    settings.armed = ReadBool(reader, "armed", settings.armed);
    settings.scanTickMs = static_cast<uint32_t>(ParseInt(Read(reader, "scan_tick_ms", "16"), 16));
    settings.offsetFeedUrl = Read(reader, "offset_feed_url", settings.offsetFeedUrl);

    auto settingsStore = std::make_unique<SettingsStore>(
        std::make_unique<IniStore>(std::move(store.value())), std::move(settings));
    if (!FileExists(path + L".keep")) {
        if (auto saved = settingsStore->Save(); !saved.ok()) {
            SX_WARN("config", "could not persist initial settings: " + saved.message);
        }
        UniqueHandle marker(::CreateFileW(LongPath(path + L".keep").c_str(), GENERIC_WRITE, 0, nullptr,
                                          OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr),
                            HandleCloser{});
    }
    return settingsStore;
}

}  // namespace sx
