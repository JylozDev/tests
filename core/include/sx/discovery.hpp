#pragma once
// Steam/ACF discovery. Everything about where the game lives is derived at
// runtime from the manifest — no hardcoded shipping-exe name, no hardcoded
// install path. Any deviation from the expected shape fails loudly with a
// diagnostic list instead of launching the wrong thing.
//
// Two layout profiles are supported and auto-detected:
//   Unreal: <game>\Binaries\Win64\*-Win64-Shipping.exe, EAC in that folder
//   Unity : <game>\<exe>.exe named by EasyAntiCheat\Settings.json, EAC at the
//           game root, EOS SDK under <game>_Data\Plugins\<arch>\
#include <cstdint>
#include <string>
#include <vector>

#include "sx/buildhash.hpp"
#include "sx/result.hpp"

namespace sx {

constexpr uint32_t kRobRunAppId = 4262460;

enum class GameProfile : uint8_t { Unknown, Unreal, Unity };
const char* GameProfileName(GameProfile profile) noexcept;

struct SteamLibrary {
    std::wstring root;
    std::wstring manifestPath;
    std::wstring installdir;
    std::wstring gameDir;
};

struct GameLayout {
    GameProfile profile = GameProfile::Unknown;
    std::wstring gameDir;
    std::wstring binariesDir;   // Unreal: <game>\Binaries\Win64 | Unity: <game>
    std::wstring shippingExe;
    std::wstring eacDir;
    std::wstring eosSdkPath;    // resolved EOS SDK dll
    std::wstring acfPath;
    std::string installdirUtf8;
    std::string eacProductId;   // Unity: EasyAntiCheat\Settings.json
    std::vector<std::string> shapeNotes;
    BuildFingerprint fingerprint;
};

/** Registry + common-path Steam root candidates, plus every `path` in
 *  libraryfolders.vdf. Registry wins ordering, but all roots are returned. */
Result<std::vector<std::wstring>> EnumerateSteamRoots(const std::string& overrideRoot);

/** Libraries that actually carry appmanifest_<appId>.acf. */
Result<std::vector<SteamLibrary>> EnumerateLibraries(const std::vector<std::wstring>& roots, uint32_t appId);

/** Full discovery + shape validation + fingerprint. Fails with Code::ShapeChanged
 *  and a populated detail block when the install no longer looks like a
 *  shipped EAC-EOS build. */
Result<GameLayout> DiscoverLayout(uint32_t appId, const std::string& overrideRoot,
                                  const std::string& overrideExe);

/** Validates an already known game directory (used by setup preflight). */
Result<GameLayout> ValidateLayout(const std::wstring& gameDir, const std::wstring& acfPath);

/** Parses `"key" "value"` out of a VDF/ACF body. */
Result<std::string> ParseVdfValue(std::string_view body, std::string_view key);

/** Parses `"key": "value"` out of a JSON body (EAC Settings.json). */
Result<std::string> ParseJsonString(std::string_view body, std::string_view key);

}  // namespace sx
