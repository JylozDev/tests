#include "handle.hpp"

#include <cstring>
#include <string>
#include <vector>

#include "sx/discovery.hpp"
#include "sx/log.hpp"
#include "sx/paths.hpp"
#include "sx/probe.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sxcore {

std::atomic<bool> g_stop{false};

namespace {

/** Adds Steam app-id hints to the inherited environment so a launch *outside*
 *  Steam still passes SteamAPI_Init (Unity build reads steam_appid.txt or the
 *  SteamAppId variable; the variable avoids writing into the install). */
std::vector<wchar_t> EnvironmentWithAppId(uint32_t appId) {
    std::vector<wchar_t> block;
    if (LPWCH current = ::GetEnvironmentStringsW()) {
        for (LPWCH p = current; *p;) {
            const size_t len = wcslen(p);
            block.insert(block.end(), p, p + len + 1);
            p += len + 1;
        }
        ::FreeEnvironmentStringsW(current);
    }
    const std::wstring app = std::to_wstring(appId);
    const std::wstring idVar = L"SteamAppId=";
    const std::wstring gameVar = L"SteamGameId=";
    const bool haveApp = block.size() && std::wstring(block.data()).rfind(idVar, 0) == 0;
    const bool haveGame = block.size() && std::wstring(block.data()).rfind(gameVar, 0) == 0;
    if (!haveApp) block.insert(block.end(), idVar.begin(), idVar.end()), block.insert(block.end(), app.begin(), app.end()), block.push_back(L'\0');
    if (!haveGame) block.insert(block.end(), gameVar.begin(), gameVar.end()), block.insert(block.end(), app.begin(), app.end()), block.push_back(L'\0');
    block.push_back(L'\0');
    return block;
}

}  // namespace

sx::PipeServer::Handler MakeHandler(sx::PipeServer& server, sx::SettingsStore& settings,
                                    sx::SessionStatus& status) {
    return [&server, &settings, &status](const sx::msg::Frame& request,
                                         sx::msg::Frame& reply) -> sx::Status {
        using sx::msg::FrameType;
        switch (request.type) {
            case FrameType::Hello: {
                sx::msg::Hello hello;
                if (!sx::msg::Decode(request.payload, hello)) {
                    return sx::Fail(sx::Code::ProtocolViolation, "bad Hello payload");
                }
                sx::msg::Probe probe;
                probe.kind = sx::msg::ProbeKind::Pipe;
                probe.source = hello.client;
                probe.symbol = "Hello";
                probe.detail = "v" + hello.clientVersion + " protocol " + std::to_string(hello.protocol);
                probe.returned = "HelloAck";
                probe.monotonicUs = sx::MonotonicMicros();
                sx::GlobalProbes().Publish(probe);

                sx::msg::HelloAck ack;
                ack.serverVersion = "0.1.0-phase1";
                ack.sessionId = server.sessionId();
                ack.pipeName = sx::ToUtf8(server.name());
                reply = sx::msg::Make(FrameType::HelloAck, 0, ack);
                return {};
            }
            case FrameType::Ping: {
                sx::msg::Ping ping;
                sx::msg::Decode(request.payload, ping);
                reply = sx::msg::Make(FrameType::Pong, 0, sx::msg::Pong{ping.nonce});
                return {};
            }

            case FrameType::ResolveRequest: {
                sx::msg::ResolveRequest resolveRequest;
                sx::msg::Decode(request.payload, resolveRequest);
                const auto& current = settings.get();

                sx::ProbeScope scope(sx::msg::ProbeKind::Resolve, "sx-core", "DiscoverLayout",
                                     "appid " + std::to_string(resolveRequest.appId));
                auto layout = sx::DiscoverLayout(resolveRequest.appId,
                                                 resolveRequest.steamRootOverride.empty()
                                                     ? current.steamRoot
                                                     : resolveRequest.steamRootOverride,
                                                 current.gameExeOverride);
                if (!layout.ok()) {
                    scope.SetReturned("ShapeChanged", false);
                    return layout.status();
                }

                sx::msg::ResolveResult result;
                result.gameDir = sx::ToUtf8(layout.value().gameDir);
                result.shippingExe = sx::ToUtf8(layout.value().shippingExe);
                result.eacDir = sx::ToUtf8(layout.value().eacDir);
                result.buildHash = layout.value().fingerprint.headerHash;
                result.packKey = layout.value().fingerprint.packKey();
                result.manifestPath = sx::ToUtf8(layout.value().acfPath);
                result.installdir = layout.value().installdirUtf8;
                result.shapeNotes = layout.value().shapeNotes;
                result.profile = sx::GameProfileName(layout.value().profile);
                result.eacProductId = layout.value().eacProductId;
                result.eosSdk = sx::ToUtf8(layout.value().eosSdkPath);
                for (const auto& candidate : sx::DataCandidates(L"offsets.json")) {
                    if (sx::FileExists(candidate)) {
                        result.packFound = true;
                        break;
                    }
                }
                status.SetBuildHash(result.packKey);
                scope.SetReturned(result.packKey, true);
                reply = sx::msg::Make(FrameType::ResolveResult, 0, result);
                return {};
            }
            case FrameType::LaunchRequest: {
                sx::msg::LaunchRequest launchRequest;
                sx::msg::Decode(request.payload, launchRequest);
                const auto& current = settings.get();

                sx::ProbeScope scope(sx::msg::ProbeKind::Launch, "sx-core", "CreateProcess",
                                     "appid " + std::to_string(launchRequest.appId));
                auto layout = sx::DiscoverLayout(launchRequest.appId, current.steamRoot,
                                                 current.gameExeOverride);
                if (!layout.ok()) {
                    scope.SetReturned("ShapeChanged", false);
                    return layout.status();
                }

                const std::wstring exe = layout.value().shippingExe;
                std::wstring commandLine = L"\"" + exe + L"\"";
                if (!launchRequest.extraArgs.empty()) {
                    commandLine += L" " + sx::ToUtf16(launchRequest.extraArgs);
                }
                std::vector<wchar_t> mutableCommand(commandLine.begin(), commandLine.end());
                mutableCommand.push_back(L'\0');

                STARTUPINFOW startup{};
                startup.cb = sizeof(startup);
                PROCESS_INFORMATION info{};
                auto environment = EnvironmentWithAppId(launchRequest.appId);
                const BOOL created = ::CreateProcessW(exe.c_str(), mutableCommand.data(), nullptr,
                                                      nullptr, FALSE,
                                                      CREATE_UNICODE_ENVIRONMENT, environment.data(),
                                                      layout.value().binariesDir.c_str(), &startup,
                                                      &info);
                if (!created) {
                    scope.SetReturned("CreateProcess failed", false);
                    return SX_WINFAIL("CreateProcessW");
                }

                sx::msg::LaunchResult result;
                result.pid = info.dwProcessId;
                result.startedUtc = sx::NowIso8601();
                result.exePath = sx::ToUtf8(exe);
                status.SetGamePid(info.dwProcessId);
                status.SetBuildHash(layout.value().fingerprint.packKey());
                status.SetBuildKnown(true);
                sx::GlobalProbes().Emit(sx::msg::ProbeKind::Launch, sx::msg::ProbeLevel::Info, "sx-core",
                                        "spawn", result.exePath,
                                        "pid " + std::to_string(result.pid));
                scope.SetReturned("pid " + std::to_string(result.pid), true);
                ::CloseHandle(info.hThread);
                ::CloseHandle(info.hProcess);
                reply = sx::msg::Make(FrameType::LaunchResult, 0, result);
                return {};
            }
            case FrameType::StatusRequest:
                reply = sx::msg::Make(FrameType::StatusSnapshot, 0, status.Snapshot());
                return {};
            case FrameType::Shutdown: {
                sx::msg::Shutdown shutdown;
                sx::msg::Decode(request.payload, shutdown);
                SX_INFO("core", "shutdown requested: " + shutdown.reason);
                g_stop = true;
                reply = sx::msg::Make(FrameType::Shutdown, 0, shutdown);
                return {};
            }
            default:
                return sx::Fail(sx::Code::NotSupported,
                                std::string("unhandled frame ") + sx::msg::FrameTypeName(request.type));
        }
    };
}

}  // namespace sxcore
