#include "sx/log.hpp"

#include <windows.h>

#include <cstdarg>
#include <cstdio>
#include <mutex>

#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {
namespace {

struct LogState {
    std::mutex mutex;
    Level level = Level::Info;
    LogSink sink;
    HANDLE file = INVALID_HANDLE_VALUE;
    bool debugger = false;
    bool stderrTee = false;
    std::string pending;
};

LogState& State() {
    static LogState state;
    return state;
}

void WriteFile(const std::string& line) {
    auto& state = State();
    if (state.file == INVALID_HANDLE_VALUE) return;
    DWORD written = 0;
    ::WriteFile(state.file, line.data(), static_cast<DWORD>(line.size()), &written, nullptr);
}

}  // namespace

const char* LevelName(Level level) noexcept {
    switch (level) {
        case Level::Trace: return "TRACE";
        case Level::Debug: return "DEBUG";
        case Level::Info: return "INFO";
        case Level::Warn: return "WARN";
        case Level::Error: return "ERROR";
    }
    return "?";
}

bool InitLogging(const LoggerOptions& options) {
    auto& state = State();
    std::lock_guard lock(state.mutex);
    state.level = options.minimum;
    state.debugger = options.teeToDebugger;
    state.stderrTee = options.teeToStderr;
    if (state.file != INVALID_HANDLE_VALUE) {
        ::CloseHandle(state.file);
        state.file = INVALID_HANDLE_VALUE;
    }
    if (!options.filePath.empty()) {
        state.file = ::CreateFileW(LongPath(options.filePath).c_str(), FILE_APPEND_DATA,
                                   FILE_SHARE_READ | FILE_SHARE_WRITE | FILE_SHARE_DELETE, nullptr,
                                   OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
        if (state.file == INVALID_HANDLE_VALUE) return false;
    }
    return true;
}

void ShutdownLogging() {
    auto& state = State();
    std::lock_guard lock(state.mutex);
    if (state.file != INVALID_HANDLE_VALUE) {
        ::CloseHandle(state.file);
        state.file = INVALID_HANDLE_VALUE;
    }
    state.sink = nullptr;
}

void SetLogSink(LogSink sink) {
    auto& state = State();
    std::lock_guard lock(state.mutex);
    state.sink = std::move(sink);
}

void SetLevel(Level level) {
    auto& state = State();
    std::lock_guard lock(state.mutex);
    state.level = level;
}

Level CurrentLevel() noexcept {
    auto& state = State();
    std::lock_guard lock(state.mutex);
    return state.level;
}

void Log(Level level, std::string_view tag, std::string_view message) {
    auto& state = State();
    LogSink sink;
    bool debugger = false, tee = false;
    {
        std::lock_guard lock(state.mutex);
        if (static_cast<int>(level) < static_cast<int>(state.level)) return;
        sink = state.sink;
        debugger = state.debugger;
        tee = state.stderrTee;
    }
    if (sink) sink(level, tag, message);

    const std::string line = NowIso8601() + " [" + LevelName(level) + "] " +
                             std::string(tag) + ": " + std::string(message) + "\r\n";
    {
        std::lock_guard lock(state.mutex);
        WriteFile(line);
    }
    if (debugger) {
        const std::wstring wide = ToUtf16(line);
        ::OutputDebugStringW(wide.c_str());
    }
    if (tee) std::fputs(line.c_str(), stderr);
}

void Logf(Level level, std::string_view tag, const char* format, ...) {
    char buffer[2048];
    va_list args;
    va_start(args, format);
    const int written = std::vsnprintf(buffer, sizeof(buffer), format, args);
    va_end(args);
    if (written <= 0) return;
    Log(level, tag, std::string_view(buffer, static_cast<size_t>(
                                               written < static_cast<int>(sizeof(buffer)) ? written
                                                                                         : sizeof(buffer) - 1)));
}

}  // namespace sx
