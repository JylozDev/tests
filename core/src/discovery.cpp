#include "sx/discovery.hpp"

#include <windows.h>

#include <algorithm>
#include <string>
#include <vector>

#include "sx/log.hpp"
#include "sx/paths.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {
namespace {

constexpr wchar_t kBalancedBinaries[] = L"Binaries";
constexpr wchar_t kWin64[] = L"Win64";
constexpr wchar_t kEac[] = L"EasyAntiCheat";

Result<std::string> ReadRegistryString(HKEY hive, const wchar_t* subkey, const wchar_t* value,
                                       REGSAM view = 0) {
    HKEY key = nullptr;
    if (::RegOpenKeyExW(hive, subkey, 0, KEY_READ | view, &key) != ERROR_SUCCESS) {
        return Fail(Code::NotFound, "registry key absent");
    }
    wchar_t buffer[1024];
    DWORD size = sizeof(buffer);
    DWORD type = 0;
    const LSTATUS status = ::RegQueryValueExW(key, value, nullptr, &type,
                                              reinterpret_cast<LPBYTE>(buffer), &size);
    ::RegCloseKey(key);
    if (status != ERROR_SUCCESS || (type != REG_SZ && type != REG_EXPAND_SZ)) {
        return Fail(Code::NotFound, "registry value absent");
    }
    std::wstring text(buffer, size / sizeof(wchar_t));
    while (!text.empty() && text.back() == L'\0') text.pop_back();
    if (type == REG_EXPAND_SZ) {
        wchar_t expanded[1024];
        const DWORD written = ::ExpandEnvironmentStringsW(text.c_str(), expanded, 1024);
        if (written > 0 && written <= 1024) text.assign(expanded, written - 1);
    }
    return ToUtf8(text);
}

Result<std::string> ReadTextFile(const std::wstring& path) {
    UniqueHandle file(::CreateFileW(LongPath(path).c_str(), GENERIC_READ,
                                    FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_EXISTING,
                                    FILE_ATTRIBUTE_NORMAL, nullptr),
                      HandleCloser{});
    if (!file) return SX_WINFAIL("CreateFile(vdf)");
    std::string body;
    char chunk[8192];
    for (;;) {
        DWORD got = 0;
        if (!::ReadFile(file.get(), chunk, sizeof(chunk), &got, nullptr)) return SX_WINFAIL("ReadFile(vdf)");
        if (got == 0) break;
        body.append(chunk, got);
    }
    return body;
}

void AddRoot(std::vector<std::wstring>& roots, const std::wstring& candidate) {
    if (candidate.empty()) return;
    std::wstring root = candidate;
    while (!root.empty() && (root.back() == L'\\' || root.back() == L'/')) root.pop_back();
    if (root.empty()) return;
    const std::string key = NormalisedKey(root);
    for (const auto& existing : roots) {
        if (NormalisedKey(existing) == key) return;
    }
    roots.push_back(root);
}

std::vector<std::wstring> ListFiles(const std::wstring& dir) {
    std::vector<std::wstring> files;
    WIN32_FIND_DATAW data{};
    HANDLE find = ::FindFirstFileW(JoinPath(dir, L"*").c_str(), &data);
    if (find == INVALID_HANDLE_VALUE) return files;
    do {
        if ((data.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) == 0) files.emplace_back(data.cFileName);
    } while (::FindNextFileW(find, &data));
    ::FindClose(find);
    return files;
}

bool HasFileMatching(const std::vector<std::wstring>& files, const std::wstring& suffix) {
    for (const auto& file : files) {
        if (EndsWithI(ToUtf8(file), ToUtf8(suffix))) return true;
    }
    return false;
}

}  // namespace

Result<std::string> ParseVdfValue(std::string_view body, std::string_view key) {
    const std::string needle = "\"" + std::string(key) + "\"";
    size_t at = 0;
    while ((at = body.find(needle, at)) != std::string_view::npos) {
        size_t pos = at + needle.size();
        while (pos < body.size() && (body[pos] == ' ' || body[pos] == '\t')) ++pos;
        if (pos >= body.size() || body[pos] != '"') {
            at = pos;
            continue;
        }
        const size_t close = body.find('"', pos + 1);
        if (close == std::string_view::npos) break;
        return std::string(body.substr(pos + 1, close - pos - 1));
    }
    return Fail(Code::NotFound, "vdf key not found: " + std::string(key));
}

const char* GameProfileName(GameProfile profile) noexcept {
    switch (profile) {
        case GameProfile::Unknown: return "unknown";
        case GameProfile::Unreal: return "unreal";
        case GameProfile::Unity: return "unity";
    }
    return "?";
}

Result<std::string> ParseJsonString(std::string_view body, std::string_view key) {
    const std::string needle = "\"" + std::string(key) + "\"";
    size_t at = body.find(needle);
    if (at == std::string_view::npos) return Fail(Code::NotFound, "json key not found: " + std::string(key));
    size_t pos = at + needle.size();
    while (pos < body.size() && (body[pos] == ' ' || body[pos] == '\t' || body[pos] == '\r' ||
                                 body[pos] == '\n')) {
        ++pos;
    }
    if (pos >= body.size() || body[pos] != ':') return Fail(Code::NotFound, "json key without value");
    ++pos;
    while (pos < body.size() && (body[pos] == ' ' || body[pos] == '\t' || body[pos] == '\r' ||
                                 body[pos] == '\n')) {
        ++pos;
    }
    if (pos >= body.size() || body[pos] != '"') return Fail(Code::NotFound, "json value not a string");
    ++pos;
    std::string value;
    for (; pos < body.size(); ++pos) {
        const char c = body[pos];
        if (c == '\\' && pos + 1 < body.size()) {
            value.push_back(body[++pos]);
            continue;
        }
        if (c == '"') return value;
        value.push_back(c);
    }
    return Fail(Code::ProtocolViolation, "unterminated json string");
}

Result<std::vector<std::wstring>> EnumerateSteamRoots(const std::string& overrideRoot) {
    if (!overrideRoot.empty()) {
        const std::wstring root = ToUtf16(overrideRoot);
        if (!DirExists(root)) return Fail(Code::NotFound, "steam root override missing", overrideRoot);
        return std::vector<std::wstring>{root};
    }

    std::vector<std::wstring> roots;
    if (auto value = ReadRegistryString(HKEY_CURRENT_USER, L"Software\\Valve\\Steam", L"SteamPath");
        value.ok()) {
        AddRoot(roots, ToUtf16(value.value()));
    }
    if (auto value = ReadRegistryString(HKEY_LOCAL_MACHINE, L"SOFTWARE\\WOW6432Node\\Valve\\Steam",
                                        L"InstallPath", KEY_WOW64_32KEY);
        value.ok()) {
        AddRoot(roots, ToUtf16(value.value()));
    }
    for (const wchar_t* drive : {L"C", L"D", L"E", L"F", L"G"}) {
        AddRoot(roots, std::wstring(drive) + L":\\Program Files (x86)\\Steam");
        AddRoot(roots, std::wstring(drive) + L":\\Steam");
        AddRoot(roots, std::wstring(drive) + L":\\SteamLibrary");
    }
    if (roots.empty()) return Fail(Code::NotFound, "no Steam root found");

    // libraryfolders.vdf yields the extra roots where the game may really sit.
    const size_t base = roots.size();
    for (size_t i = 0; i < base; ++i) {
        const std::wstring vdf = JoinPath(roots[i], L"steamapps", L"libraryfolders.vdf");
        auto body = ReadTextFile(vdf);
        if (!body.ok()) continue;
        for (auto line : SplitView(body.value(), '\n')) {
            if (line.find("\"path\"") == std::string_view::npos) continue;
            if (auto parsed = ParseVdfValue(line, "path"); parsed.ok()) {
                AddRoot(roots, ToUtf16(parsed.value()));
            }
        }
    }
    return roots;
}

Result<std::vector<SteamLibrary>> EnumerateLibraries(const std::vector<std::wstring>& roots,
                                                     uint32_t appId) {
    std::vector<SteamLibrary> libraries;
    const std::wstring manifestName = L"appmanifest_" + std::to_wstring(appId) + L".acf";

    for (const auto& root : roots) {
        const std::wstring apps = JoinPath(root, L"steamapps");
        const std::wstring manifest = JoinPath(apps, manifestName);
        if (!FileExists(manifest)) continue;

        auto body = ReadTextFile(manifest);
        if (!body.ok()) {
            SX_WARN("steam", "manifest unreadable: " + ToUtf8(manifest));
            continue;
        }
        auto installdir = ParseVdfValue(body.value(), "installdir");
        if (!installdir.ok()) {
            SX_WARN("steam", "manifest lacks installdir (app not installed?)");
            continue;
        }
        SteamLibrary library;
        library.root = root;
        library.manifestPath = manifest;
        library.installdir = ToUtf16(installdir.value());
        library.gameDir = JoinPath(apps, L"common", library.installdir);
        libraries.push_back(std::move(library));
    }
    return libraries;
}

namespace {

GameProfile DetectProfile(const std::wstring& gameDir) {
    // Unity ships <Exe>_Data beside the player; Unreal ships Binaries\Win64.
    WIN32_FIND_DATAW data{};
    HANDLE find = ::FindFirstFileW(JoinPath(gameDir, L"*_Data").c_str(), &data);
    if (find != INVALID_HANDLE_VALUE) {
        const bool isDir = (data.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) != 0;
        ::FindClose(find);
        if (isDir) return GameProfile::Unity;
    }
    if (DirExists(JoinPath(gameDir, L"Binaries"))) return GameProfile::Unreal;
    return GameProfile::Unknown;
}

std::wstring FirstDataDir(const std::wstring& gameDir) {
    WIN32_FIND_DATAW data{};
    HANDLE find = ::FindFirstFileW(JoinPath(gameDir, L"*_Data").c_str(), &data);
    if (find == INVALID_HANDLE_VALUE) return {};
    const std::wstring dir =
        (data.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) ? JoinPath(gameDir, data.cFileName) : L"";
    ::FindClose(find);
    return dir;
}

/** Finds the EOS SDK dll under a Unity data folder (one level into Plugins). */
std::wstring FindEosSdkUnder(const std::wstring& dataDir) {
    const std::wstring plugins = JoinPath(dataDir, L"Plugins");
    WIN32_FIND_DATAW data{};
    HANDLE find = ::FindFirstFileW(JoinPath(plugins, L"*").c_str(), &data);
    if (find == INVALID_HANDLE_VALUE) return {};
    std::wstring found;
    do {
        if ((data.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) == 0) continue;
        if (data.cFileName[0] == L'.') continue;
        const std::wstring archDir = JoinPath(plugins, data.cFileName);
        if (HasFileMatching(ListFiles(archDir), L"EOSSDK-Win64-Shipping.dll")) {
            found = JoinPath(archDir, L"EOSSDK-Win64-Shipping.dll");
            break;
        }
    } while (::FindNextFileW(find, &data));
    ::FindClose(find);
    return found;
}

}  // namespace

Result<GameLayout> ValidateLayout(const std::wstring& gameDir, const std::wstring& acfPath) {
    GameLayout layout;
    layout.gameDir = gameDir;
    layout.acfPath = acfPath;

    std::vector<std::string> notes;
    auto fail = [&](std::string message) {
        return Status(Code::ShapeChanged, std::move(message), Join(notes, "\n"));
    };

    if (!DirExists(gameDir)) {
        notes.push_back("game dir missing: " + ToUtf8(gameDir));
        return fail("game directory does not exist");
    }

    layout.profile = DetectProfile(gameDir);
    if (layout.profile == GameProfile::Unknown) {
        notes.push_back("neither <game>_Data nor Binaries\\ present in " + ToUtf8(gameDir));
        return fail("unrecognised game layout");
    }
    layout.binariesDir = layout.profile == GameProfile::Unreal
                             ? JoinPath(gameDir, kBalancedBinaries, kWin64)
                             : gameDir;
    layout.eacDir = layout.profile == GameProfile::Unreal ? JoinPath(layout.binariesDir, kEac)
                                                          : JoinPath(gameDir, kEac);

    if (!DirExists(layout.eacDir)) {
        notes.push_back("expected EAC dir missing: " + ToUtf8(layout.eacDir));
        return fail("EasyAntiCheat directory missing");
    }

    // ---- executable ---------------------------------------------------------
    if (layout.profile == GameProfile::Unreal) {
        const auto binaries = ListFiles(layout.binariesDir);
        std::vector<std::wstring> shipping;
        for (const auto& file : binaries) {
            if (EndsWithI(ToUtf8(file), "-win64-shipping.exe")) shipping.push_back(file);
        }
        if (shipping.empty()) {
            notes.push_back("no *-Win64-Shipping.exe in " + ToUtf8(layout.binariesDir));
            return fail("shipping executable not found");
        }
        if (shipping.size() > 1) {
            for (const auto& candidate : shipping) notes.push_back("candidate: " + ToUtf8(candidate));
            return fail("ambiguous shipping executable (" + std::to_string(shipping.size()) + ")");
        }
        layout.shippingExe = JoinPath(layout.binariesDir, shipping.front());
    } else {
        // Unity: EasyAntiCheat\Settings.json names the real player executable.
        const std::wstring settingsPath = JoinPath(layout.eacDir, L"Settings.json");
        auto body = ReadTextFile(settingsPath);
        if (!body.ok()) {
            notes.push_back("EasyAntiCheat\\Settings.json unreadable");
            return fail("EAC settings missing");
        }
        auto executable = ParseJsonString(body.value(), "executable");
        if (!executable.ok()) {
            notes.push_back("Settings.json lacks \"executable\"");
            return fail("EAC settings changed");
        }
        layout.shippingExe = JoinPath(gameDir, ToUtf16(executable.value()));
        layout.eacProductId = ParseJsonString(body.value(), "productid").value_or(std::string());
        if (!FileExists(layout.shippingExe)) {
            notes.push_back("named executable missing: " + ToUtf8(layout.shippingExe));
            return fail("executable from Settings.json does not exist");
        }
        if (EndsWithI(ToUtf8(layout.shippingExe), "start_protected_game.exe")) {
            notes.push_back("Settings.json points at the EAC bootstrap, not the player");
            return fail("unexpected executable in EAC settings");
        }
        if (layout.eacProductId.empty()) notes.push_back("productid absent from Settings.json");
    }

    // ---- EOS SDK ------------------------------------------------------------
    if (layout.profile == GameProfile::Unreal) {
        if (!HasFileMatching(ListFiles(layout.binariesDir), L"EOSSDK-Win64-Shipping.dll")) {
            notes.push_back("EOSSDK-Win64-Shipping.dll absent from " + ToUtf8(layout.binariesDir));
            return fail("EOS SDK not found beside the executable");
        }
        layout.eosSdkPath = JoinPath(layout.binariesDir, L"EOSSDK-Win64-Shipping.dll");
    } else {
        const std::wstring dataDir = FirstDataDir(gameDir);
        if (dataDir.empty()) {
            notes.push_back("no <exe>_Data directory");
            return fail("data directory missing");
        }
        layout.eosSdkPath = FindEosSdkUnder(dataDir);
        if (layout.eosSdkPath.empty()) {
            notes.push_back("EOSSDK-Win64-Shipping.dll not found under Data\\Plugins");
            return fail("EOS SDK not found");
        }
    }

    // ---- EAC directory contents --------------------------------------------
    const auto eacFiles = ListFiles(layout.eacDir);
    if (!HasFileMatching(eacFiles, L"EasyAntiCheat_EOS_Setup.exe")) {
        notes.push_back("EasyAntiCheat_EOS_Setup.exe missing");
        return fail("EAC installer missing");
    }
    if (layout.profile == GameProfile::Unreal) {
        // Unreal keeps extracted driver artifacts in-tree.
        size_t missing = 0;
        for (const wchar_t* suffix : {L".sys", L".service"}) {
            if (!HasFileMatching(eacFiles, suffix)) {
                ++missing;
                notes.push_back(std::string("missing EAC entry: ") + ToUtf8(suffix));
            }
        }
        if (missing) return fail("EAC directory shape changed");
    } else if (!DirExists(JoinPath(layout.eacDir, L"Certificates"))) {
        // Unity keeps only config + certs at rest; the driver ships in Setup.exe.
        notes.push_back("EasyAntiCheat\\Certificates missing");
        return fail("EAC certificate store missing");
    }
    for (const auto& file : eacFiles) notes.push_back("eac: " + ToUtf8(file));

    auto fingerprint = FingerprintBuild(layout.shippingExe);
    if (!fingerprint.ok()) {
        notes.push_back("fingerprint failed: " + fingerprint.status().message);
        return fail("cannot fingerprint the game executable");
    }
    layout.fingerprint = fingerprint.value();
    notes.push_back(std::string("profile: ") + GameProfileName(layout.profile));
    notes.push_back("build: " + layout.fingerprint.packKey());
    layout.shapeNotes = std::move(notes);
    return layout;
}

Result<GameLayout> DiscoverLayout(uint32_t appId, const std::string& overrideRoot,
                                  const std::string& overrideExe) {
    if (!overrideExe.empty()) {
        const std::wstring exe = ToUtf16(overrideExe);
        if (!FileExists(exe)) return Fail(Code::NotFound, "exe override missing", overrideExe);
        const size_t slash = exe.find_last_of(L"\\/");
        const std::wstring binaries = slash == std::wstring::npos ? std::wstring() : exe.substr(0, slash);
        const std::wstring gameDir = JoinPath(binaries, L"..");
        auto layout = ValidateLayout(gameDir, L"");
        if (!layout.ok()) return layout.status();
        return layout;
    }

    auto roots = EnumerateSteamRoots(overrideRoot);
    if (!roots.ok()) return roots.status();

    auto libraries = EnumerateLibraries(roots.value(), appId);
    if (!libraries.ok()) return libraries.status();
    if (libraries.value().empty()) {
        return Fail(Code::NotFound, "app manifest not found in any library",
                    "appid " + std::to_string(appId));
    }

    std::vector<std::string> notes;
    for (const auto& library : libraries.value()) {
        auto layout = ValidateLayout(library.gameDir, library.manifestPath);
        if (layout.ok()) {
            layout.value().installdirUtf8 = ToUtf8(library.installdir);
            return layout;
        }
        notes.push_back("[" + ToUtf8(library.gameDir) + "] " + layout.status().message);
        notes.push_back(layout.status().detail);
    }
    return Fail(Code::ShapeChanged, "no install passed shape validation", Join(notes, "\n"));
}

}  // namespace sx

