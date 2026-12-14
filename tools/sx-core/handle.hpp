#pragma once
#include <windows.h>

#include <atomic>

#include "sx/config.hpp"
#include "sx/ipc/pipe.hpp"
#include "sx/status.hpp"

namespace sxcore {

/** Set from the console handler and from a Shutdown frame. */
extern std::atomic<bool> g_stop;

sx::PipeServer::Handler MakeHandler(sx::PipeServer& server, sx::SettingsStore& settings,
                                    sx::SessionStatus& status);

}  // namespace sxcore
