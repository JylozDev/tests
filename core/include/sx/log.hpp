#pragma once
// Logging: level filter, optional file sink, optional in-memory sink that the
// probe console tails. Never throws; safe from any thread.
#include <cstdint>
#include <functional>
#include <string>
#include <string_view>

namespace sx {

enum class Level : uint8_t { Trace, Debug, Info, Warn, Error };

const char* LevelName(Level level) noexcept;

using LogSink = std::function<void(Level, std::string_view tag, std::string_view message)>;

struct LoggerOptions {
    Level minimum = Level::Info;
    std::wstring filePath;       // empty: file sink disabled
    bool teeToDebugger = false;  // OutputDebugString
    bool teeToStderr = false;
};

/** Installs process-wide sinks. Returns false if the log file cannot be opened. */
bool InitLogging(const LoggerOptions& options);
void ShutdownLogging();
void SetLogSink(LogSink sink);
void SetLevel(Level level);
Level CurrentLevel() noexcept;

void Log(Level level, std::string_view tag, std::string_view message);
void Logf(Level level, std::string_view tag, const char* format, ...);

}  // namespace sx

#define SX_TAG_NAME_(x) #x
#define SX_LOG(level, tag, msg) ::sx::Log((level), (tag), (msg))
#define SX_INFO(tag, msg) ::sx::Log(::sx::Level::Info, (tag), (msg))
#define SX_WARN(tag, msg) ::sx::Log(::sx::Level::Warn, (tag), (msg))
#define SX_ERROR(tag, msg) ::sx::Log(::sx::Level::Error, (tag), (msg))
#define SX_DEBUG(tag, msg) ::sx::Log(::sx::Level::Debug, (tag), (msg))
