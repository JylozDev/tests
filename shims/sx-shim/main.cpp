// sx-shim — launch interception. Stable entry point registered for
// steam://rungameid/<appid> and for the "Launch" button. Resolves the install
// from the Steam manifest, validates the shape, and asks sx-core to spawn the
// shipping exe directly (bypassing EasyAntiCheat_EOS_Setup.exe).
//
// Exit codes: 0 ok, 2 usage, 3 not found, 4 shape changed, 5 transport, 6 launch.
#include <windows.h>

#include <cstdio>
#include <string>
#include <vector>

#include "sx/discovery.hpp"
#include "sx/ipc/pipe.hpp"
#include "sx/paths.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace {

struct Options {
    bool resolveOnly = false;
    bool json = false;
    bool noLaunch = false;
    std::string sandbox = "live";
    std::string steamRoot;
    std::string exeOverride;
    std::string extraArgs;
    uint32_t appId = sx::kRobRunAppId;
    uint32_t connectTimeoutMs = 4000;
};

void Usage() {
    std::printf(
        "sx-shim — Singularity-X launch interception\n"
        "  sx-shim [--resolve] [--json] [--sandbox NAME] [--steam-root PATH]\n"
        "          [--exe PATH] [--appid N] [--connect-timeout MS] [-- ARGS...]\n"
        "  steam://rungameid/4262460 is accepted as the first argument.\n");
}

void PrintShapeFailure(const sx::Status& status) {
    std::fprintf(stderr, "\nSHAPE VALIDATION FAILED (%s)\n  %s\n", sx::CodeName(status.code),
                 status.message.c_str());
    if (!status.detail.empty()) std::fprintf(stderr, "\nDiagnostics:\n%s\n", status.detail.c_str());
    std::fprintf(stderr,
                 "\nNothing was launched. Verify the app is installed, then re-run with\n"
                 "  --steam-root <path>   if Steam lives somewhere unusual.\n");
}

std::string JsonEscaped(const std::string& text) {
    std::string out;
    for (char c : text) {
        if (c == '"' || c == '\\') out.push_back('\\');
        if (c == '\n') {
            out += "\\n";
            continue;
        }
        out.push_back(c);
    }
    return out;
}

bool ParseArgs(int argc, wchar_t** argv, Options& options, size_t& passthroughFrom) {
    passthroughFrom = static_cast<size_t>(argc);
    for (int i = 1; i < argc; ++i) {
        const std::wstring arg = argv[i];
        auto takeNext = [&](std::string& target) -> bool {
            if (i + 1 >= argc) return false;
            target = sx::ToUtf8(argv[++i]);
            return true;
        };
        if (arg == L"--resolve") options.resolveOnly = true;
        else if (arg == L"--json") options.json = true;
        else if (arg == L"--no-launch") options.noLaunch = true;
        else if (arg == L"--sandbox") { if (!takeNext(options.sandbox)) return false; }
        else if (arg == L"--steam-root") { if (!takeNext(options.steamRoot)) return false; }
        else if (arg == L"--exe") { if (!takeNext(options.exeOverride)) return false; }
        else if (arg == L"--appid") {
            std::string value;
            if (!takeNext(value)) return false;
            options.appId = static_cast<uint32_t>(std::stoul(value));
        } else if (arg == L"--connect-timeout") {
            std::string value;
            if (!takeNext(value)) return false;
            options.connectTimeoutMs = static_cast<uint32_t>(std::stoul(value));
        } else if (arg == L"--help" || arg == L"-h") {
            Usage();
            return false;
        } else if (arg == L"--") {
            passthroughFrom = static_cast<size_t>(i + 1);
            return true;
        } else if (arg.starts_with(L"steam://")) {
            const std::string url = sx::ToUtf8(arg);
            const size_t slash = url.find_last_of('/');
            if (slash != std::string::npos) {
                const std::string id = url.substr(slash + 1);
                if (!id.empty()) options.appId = static_cast<uint32_t>(std::stoul(id));
            }
        } else {
            std::fprintf(stderr, "unknown argument: %s\n", sx::ToUtf8(arg).c_str());
            return false;
        }
    }
    return true;
}

/** Starts sx-core beside us when no host is running. */
bool SpawnCore(const std::string& sandbox) {
    const std::wstring core = sx::JoinPath(sx::ExeDir(), L"sx-core.exe");
    if (!sx::FileExists(core)) {
        std::fprintf(stderr, "sx-core.exe not found beside the shim (%s)\n", sx::ToUtf8(core).c_str());
        return false;
    }
    std::wstring commandLine = L"\"" + core + L"\" --sandbox \"" + sx::ToUtf16(sandbox) + L"\"";
    std::vector<wchar_t> mutableCommand(commandLine.begin(), commandLine.end());
    mutableCommand.push_back(L'\0');

    STARTUPINFOW startup{};
    startup.cb = sizeof(startup);
    PROCESS_INFORMATION info{};
    if (!::CreateProcessW(core.c_str(), mutableCommand.data(), nullptr, nullptr, FALSE,
                          CREATE_NEW_PROCESS_GROUP, nullptr, sx::ExeDir().c_str(), &startup, &info)) {
        std::fprintf(stderr, "could not start sx-core: %lu\n", ::GetLastError());
        return false;
    }
    ::CloseHandle(info.hThread);
    ::CloseHandle(info.hProcess);
    return true;
}

}  // namespace

int wmain(int argc, wchar_t** argv) {
    ::SetConsoleOutputCP(CP_UTF8);
    Options options;
    size_t passthroughFrom = argc;
    if (!ParseArgs(argc, argv, options, passthroughFrom)) {
        Usage();
        return 2;
    }
    std::vector<std::string> extra;
    for (size_t i = passthroughFrom; i < static_cast<size_t>(argc); ++i) {
        extra.push_back(sx::ToUtf8(argv[i]));
    }
    options.extraArgs = sx::Join(extra, " ");

    // Resolve locally first so a broken install fails loudly, host or no host.
    auto layout = sx::DiscoverLayout(options.appId, options.steamRoot, options.exeOverride);
    if (!layout.ok()) {
        PrintShapeFailure(layout.status());
        return (layout.status().code == sx::Code::ShapeChanged) ? 4 : 3;
    }

    const auto& value = layout.value();
    if (options.json) {
        std::printf(
            "{\"profile\":\"%s\",\"gameDir\":\"%s\",\"shippingExe\":\"%s\",\"eacDir\":\"%s\","
            "\"buildHash\":\"%s\",\"packKey\":\"%s\",\"manifest\":\"%s\",\"productId\":\"%s\","
            "\"eosSdk\":\"%s\",\"notes\":[",
            JsonEscaped(value.profile == sx::GameProfile::Unity ? "unity" : "unreal").c_str(),
            JsonEscaped(sx::ToUtf8(value.gameDir)).c_str(),
            JsonEscaped(sx::ToUtf8(value.shippingExe)).c_str(),
            JsonEscaped(sx::ToUtf8(value.eacDir)).c_str(), value.fingerprint.headerHash.c_str(),
            value.fingerprint.packKey().c_str(), JsonEscaped(sx::ToUtf8(value.acfPath)).c_str(),
            JsonEscaped(value.eacProductId).c_str(),
            JsonEscaped(sx::ToUtf8(value.eosSdkPath)).c_str());
        for (size_t i = 0; i < value.shapeNotes.size(); ++i) {
            std::printf("%s\"%s\"", i ? "," : "", JsonEscaped(value.shapeNotes[i]).c_str());
        }
        std::printf("]}\n");
    } else {
        std::printf("profile   : %s\n", sx::GameProfileName(value.profile));
        std::printf("game      : %s\n", sx::ToUtf8(value.gameDir).c_str());
        std::printf("executable: %s\n", sx::ToUtf8(value.shippingExe).c_str());
        std::printf("eac dir   : %s\n", sx::ToUtf8(value.eacDir).c_str());
        std::printf("eos sdk   : %s\n", sx::ToUtf8(value.eosSdkPath).c_str());
        if (!value.eacProductId.empty()) {
            std::printf("product id: %s\n", value.eacProductId.c_str());
        }
        std::printf("build     : %s\n", value.fingerprint.packKey().c_str());
        for (const auto& note : value.shapeNotes) std::printf("  note: %s\n", note.c_str());
    }
    if (options.resolveOnly || options.noLaunch) return 0;

    sx::PipeClient client;
    auto connected = client.Connect(sx::PipeName(options.sandbox));
    if (!connected.ok()) {
        std::printf("starting sx-core...\n");
        if (!SpawnCore(options.sandbox)) return 5;
        connected = client.Connect(sx::PipeName(options.sandbox), options.connectTimeoutMs);
        if (!connected.ok()) {
            std::fprintf(stderr, "no sx-core after %.1fs: %s\n", options.connectTimeoutMs / 1000.0,
                         connected.message.c_str());
            return 5;
        }
    }

    if (auto hello = client.Hello("sx-shim", "0.1.0"); !hello.ok()) {
        std::fprintf(stderr, "handshake failed: %s\n", hello.message.c_str());
        return 5;
    }

    sx::msg::LaunchRequest request;
    request.appId = options.appId;
    request.extraArgs = options.extraArgs;
    auto reply =
        client.Call(sx::msg::Make(sx::msg::FrameType::LaunchRequest, client.NextSeq(), request), 30'000);
    if (!reply.ok()) {
        std::fprintf(stderr, "launch call failed: %s\n", reply.status().message.c_str());
        return 6;
    }
    if (reply.value().errorCode != 0) {
        std::fprintf(stderr, "launch error %u: %s\n", reply.value().errorCode,
                     reply.value().errorText.c_str());
        return reply.value().errorCode == static_cast<uint32_t>(sx::Code::ShapeChanged) ? 4 : 6;
    }

    sx::msg::LaunchResult result;
    if (!sx::msg::Decode(reply.value().payload, result)) {
        std::fprintf(stderr, "malformed LaunchResult\n");
        return 6;
    }
    std::printf("launched pid %u at %s\n", result.pid, result.startedUtc.c_str());
    client.Close();
    return 0;
}

