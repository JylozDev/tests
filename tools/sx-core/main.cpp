// sx-core — the host process. Owns the pipe, the journal, discovery and (from
// phase 2 on) the EAC/EOS emulation state machine. Never touches the game
// except to start it and to hold the one handle handed to the feature layer.
#include <windows.h>

#include <atomic>
#include <chrono>
#include <cstdio>
#include <memory>
#include <string>
#include <thread>
#include <vector>

#include "handle.hpp"

#include "sx/config.hpp"
#include "sx/discovery.hpp"
#include "sx/ipc/pipe.hpp"
#include "sx/journal.hpp"
#include "sx/log.hpp"
#include "sx/paths.hpp"
#include "sx/probe.hpp"
#include "sx/status.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace {

BOOL WINAPI OnConsoleCtrl(DWORD type) {
    if (type == CTRL_C_EVENT || type == CTRL_BREAK_EVENT || type == CTRL_CLOSE_EVENT) {
        sxcore::g_stop = true;
        return TRUE;
    }
    return FALSE;
}

struct Options {
    std::string sandbox = "live";
    std::wstring journalPath;
    bool verbose = false;
};

Options ParseArgs(int argc, wchar_t** argv) {
    Options options;
    for (int i = 1; i < argc; ++i) {
        const std::wstring arg = argv[i];
        auto next = [&]() -> std::wstring { return (i + 1 < argc) ? argv[++i] : std::wstring(); };
        if (arg == L"--sandbox") options.sandbox = sx::ToUtf8(next());
        else if (arg == L"--journal") options.journalPath = next();
        else if (arg == L"--verbose") options.verbose = true;
    }
    return options;
}

}  // namespace

int wmain(int argc, wchar_t** argv) {
    ::SetConsoleCtrlHandler(OnConsoleCtrl, TRUE);
    const Options options = ParseArgs(argc, argv);

    auto dirs = sx::EnsureDirs();
    if (!dirs.ok()) {
        std::fwprintf(stderr, L"cannot create state dirs: %hs\n", dirs.status().message.c_str());
        return 2;
    }

    sx::LoggerOptions logOptions;
    logOptions.minimum = options.verbose ? sx::Level::Debug : sx::Level::Info;
    logOptions.filePath = sx::JoinPath(dirs.value().logs, L"sx-core.log");
    sx::InitLogging(logOptions);

    sx::PipeServer server;

    // Probe bus -> subscribed UI clients.
    const size_t probeSub = sx::GlobalProbes().Subscribe([&](const sx::msg::Probe& probe) {
        if (server.running()) server.Broadcast(sx::msg::Make(sx::msg::FrameType::Probe, 0, probe));
    });

    // Log sink -> same clients, so the probe console shows one merged stream.
    sx::SetLogSink([&](sx::Level level, std::string_view tag, std::string_view message) {
        if (!server.running()) return;
        sx::msg::LogEvent event;
        event.level = static_cast<uint16_t>(level);
        event.tag = std::string(tag);
        event.message = std::string(message);
        server.Broadcast(sx::msg::Make(sx::msg::FrameType::LogEvent, 0, event));
    });

    auto settings = sx::OpenSettings();
    if (!settings.ok()) {
        SX_ERROR("core", "settings load failed: " + settings.status().message);
        return 3;
    }

    auto journal = sx::Journal::Open(options.journalPath.empty() ? sx::DefaultJournalPath()
                                                                 : options.journalPath);
    if (!journal.ok()) {
        SX_ERROR("core", "journal open failed: " + journal.status().message);
        return 4;
    }
    SX_INFO("core", "journal at " + sx::ToUtf8(journal.value().path()));

    sx::SessionStatus& status = sx::GlobalStatus();
    status.MarkStock();

    // Handler body lives in handle.cpp to keep this file readable.
    sx::PipeServer::Handler handler = sxcore::MakeHandler(server, *settings.value(), status);

    sx::ServerOptions serverOptions;
    serverOptions.sandbox = options.sandbox;
    if (auto started = server.Start(serverOptions, handler); !started.ok()) {
        SX_ERROR("core", "pipe start failed: " + started.message);
        return 5;
    }

    // Handshake line the shim/supervisor greps from stdout.
    std::printf("READY %s %s\n", sx::ToUtf8(server.name()).c_str(), server.sessionId().c_str());
    std::fflush(stdout);

    while (!sxcore::g_stop) std::this_thread::sleep_for(std::chrono::milliseconds(100));

    server.Stop();
    sx::GlobalProbes().Unsubscribe(probeSub);
    sx::SetLogSink(nullptr);
    if (auto saved = settings.value()->Save(); !saved.ok()) {
        SX_WARN("core", "settings save failed: " + saved.message);
    }
    SX_INFO("core", "stopped");
    sx::ShutdownLogging();
    return 0;
}
