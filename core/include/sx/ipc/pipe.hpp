#pragma once
// Named-pipe transport. One name per session and sandbox; the default sandbox
// is "live" and self-tests use a random one so they never collide with a real
// armed session.
//
// Server: blocking instances (PIPE_WAIT) with one worker thread per connection.
// Deliberate Phase-1 choice — overlapped I/O buys nothing under ~8 clients and
// costs a lot of error-path surface (see DECISIONS.md D-05).
#include <windows.h>

#include <atomic>
#include <cstdint>
#include <functional>
#include <map>
#include <memory>
#include <mutex>
#include <string>
#include <thread>
#include <vector>

#include "sx/proto/messages.hpp"
#include "sx/result.hpp"

namespace sx {

constexpr wchar_t kPipePrefix[] = L"\\\\.\\pipe\\singularityx.v1.";

std::wstring PipeName(const std::string& sandbox);
std::wstring PipeNameFromSession(const std::string& sandbox, const std::string& sessionId);

/** Incremental frame reader/writer over a HANDLE (blocking). */
Result<msg::Frame> ReadFrame(HANDLE pipe, uint32_t timeoutMs = 10'000);
Status WriteFrame(HANDLE pipe, const msg::Frame& frame);

struct ServerOptions {
    std::string sandbox = "live";
    int maxClients = 8;
    std::string sessionId;
};

class PipeServer {
public:
    using Handler = std::function<Status(const msg::Frame&, msg::Frame& reply)>;

    PipeServer();
    ~PipeServer();

    Status Start(ServerOptions options, Handler handler);
    Status Stop();
    bool running() const noexcept { return running_; }
    const std::wstring& name() const noexcept { return name_; }
    const std::string& sessionId() const noexcept { return sessionId_; }
    uint32_t connectionCount() const;

    /** Fan-out to every *subscribed* client (probe/log stream). */
    void Broadcast(const msg::Frame& frame, bool onlySubscribers = true);

private:
    void AcceptLoop();
    void ServeClient(std::shared_ptr<class Connection> connection);

    std::wstring name_;
    std::string sessionId_;
    HANDLE first_ = INVALID_HANDLE_VALUE;
    std::atomic<bool> running_{false};
    std::thread acceptThread_;
    Handler handler_;
    mutable std::mutex clientsMutex_;
    std::map<uint64_t, std::shared_ptr<class Connection>> clients_;
    std::atomic<uint64_t> nextClientId_{1};
    std::atomic<uint32_t> connections_{0};
};

class PipeClient {
public:
    PipeClient();
    ~PipeClient();

    Status Connect(const std::wstring& name, uint32_t timeoutMs = 5'000);
    Status Hello(const std::string& client, const std::string& version);
    /** Sends and waits for the matching replyTo frame (synchronous). */
    Result<msg::Frame> Call(const msg::Frame& request, uint32_t timeoutMs = 10'000);
    Status Send(const msg::Frame& frame);
    uint64_t NextSeq() noexcept { return ++seq_; }
    bool connected() const noexcept { return pipe_ != INVALID_HANDLE_VALUE; }
    const std::string& sessionId() const noexcept { return sessionId_; }
    void Close();

private:
    HANDLE pipe_ = INVALID_HANDLE_VALUE;
    std::string sessionId_;
    std::atomic<uint64_t> seq_{0};
};

}  // namespace sx
