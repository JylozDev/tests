#include "sx/ipc/pipe.hpp"

#include <windows.h>

#include <cstdio>
#include <cstring>

#include "sx/log.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {
namespace {

Result<std::vector<uint8_t>> ReadExact(HANDLE pipe, size_t size) {
    std::vector<uint8_t> buffer(size);
    size_t got = 0;
    while (got < size) {
        DWORD chunk = 0;
        if (!::ReadFile(pipe, buffer.data() + got, static_cast<DWORD>(size - got), &chunk, nullptr)) {
            const DWORD error = ::GetLastError();
            if (error == ERROR_MORE_DATA && chunk > 0) {
                got += chunk;
                continue;
            }
            return SX_WINFAIL_ERR("ReadFile(pipe)", error);
        }
        if (chunk == 0) return Fail(Code::PipeUnavailable, "peer closed");
        got += chunk;
    }
    return buffer;
}

/** Polling variant: honours `timeoutMs` on a blocking pipe handle. */
Result<std::vector<uint8_t>> ReadExactTimed(HANDLE pipe, size_t size, uint32_t timeoutMs) {
    const ULONGLONG deadline = ::GetTickCount64() + timeoutMs;
    std::vector<uint8_t> buffer(size);
    size_t got = 0;
    while (got < size) {
        DWORD available = 0;
        if (!::PeekNamedPipe(pipe, nullptr, 0, nullptr, &available, nullptr)) {
            return SX_WINFAIL("PeekNamedPipe");
        }
        if (available > 0) {
            const size_t want = (available < size - got) ? available : size - got;
            DWORD chunk = 0;
            if (!::ReadFile(pipe, buffer.data() + got, static_cast<DWORD>(want), &chunk, nullptr)) {
                return SX_WINFAIL("ReadFile(pipe)");
            }
            if (chunk == 0) return Fail(Code::PipeUnavailable, "peer closed");
            got += chunk;
            continue;
        }
        if (::GetTickCount64() >= deadline) return Fail(Code::Timeout, "read timed out");
        ::Sleep(4);
    }
    return buffer;
}

}  // namespace

std::wstring PipeName(const std::string& sandbox) {
    const std::wstring suffix = sandbox.empty() ? L"live" : ToUtf16(sandbox);
    return std::wstring(kPipePrefix) + suffix;
}

std::wstring PipeNameFromSession(const std::string& sandbox, const std::string& sessionId) {
    return PipeName(sandbox) + L"." + ToUtf16(sessionId);
}

Result<msg::Frame> ReadFrame(HANDLE pipe, uint32_t timeoutMs) {
    timeoutMs = timeoutMs == 0 ? 0xFFFFFFFFu : timeoutMs;
    auto header = ReadExactTimed(pipe, sizeof(uint32_t), timeoutMs);
    if (!header.ok()) return header.status();
    uint32_t length = 0;
    std::memcpy(&length, header.value().data(), sizeof(length));
    if (length == 0) return Fail(Code::ProtocolViolation, "zero-length frame");
    if (length > wire::kMaxFrameBytes) return Fail(Code::ProtocolViolation, "oversized frame");

    auto body = ReadExactTimed(pipe, length, timeoutMs);
    if (!body.ok()) return body.status();
    return msg::DecodeFrame(std::span<const uint8_t>(body.value()));
}

Status WriteFrame(HANDLE pipe, const msg::Frame& frame) {
    auto encoded = msg::EncodeFrame(frame);
    if (!encoded.ok()) return encoded.status();

    std::vector<uint8_t> buffer(sizeof(uint32_t) + encoded.value().size());
    const uint32_t length = static_cast<uint32_t>(encoded.value().size());
    std::memcpy(buffer.data(), &length, sizeof(length));
    std::memcpy(buffer.data() + sizeof(uint32_t), encoded.value().data(), encoded.value().size());

    size_t sent = 0;
    while (sent < buffer.size()) {
        DWORD chunk = 0;
        if (!::WriteFile(pipe, buffer.data() + sent, static_cast<DWORD>(buffer.size() - sent), &chunk,
                         nullptr)) {
            return SX_WINFAIL("WriteFile(pipe)");
        }
        sent += chunk;
    }
    return {};
}

/** One accepted client. */
class Connection {
public:
    explicit Connection(UniqueHandle pipe, uint64_t id) : pipe_(std::move(pipe)), id_(id) {}
    ~Connection() { Close(); }

    HANDLE handle() const noexcept { return pipe_.get(); }
    uint64_t id() const noexcept { return id_; }
    bool subscriber() const noexcept { return subscriber_; }
    void setSubscriber(bool value) noexcept { subscriber_ = value; }

    Status Send(const msg::Frame& frame) {
        std::lock_guard lock(writeMutex_);
        if (!pipe_) return Fail(Code::PipeUnavailable, "closed");
        return WriteFrame(pipe_.get(), frame);
    }

    void Close() {
        std::lock_guard lock(writeMutex_);
        pipe_.reset();
    }

private:
    UniqueHandle pipe_;
    uint64_t id_ = 0;
    std::atomic<bool> subscriber_{false};
    std::mutex writeMutex_;
};

PipeServer::PipeServer() : sessionId_(Uuid4()) {}
PipeServer::~PipeServer() { Stop(); }

Status PipeServer::Start(ServerOptions options, Handler handler) {
    if (running_) return Fail(Code::AlreadyExists, "server already running");
    sessionId_ = options.sessionId.empty() ? Uuid4() : options.sessionId;
    name_ = PipeName(options.sandbox);
    handler_ = std::move(handler);

    const DWORD buffer = static_cast<DWORD>(wire::kMaxFrameBytes);
    (void)buffer;
    first_ = INVALID_HANDLE_VALUE;
    running_ = true;
    acceptThread_ = std::thread([this] { AcceptLoop(); });
    SX_INFO("ipc", "listening on " + ToUtf8(name_));
    return {};
}

Status PipeServer::Stop() {
    if (!running_.exchange(false)) return {};

    // Dial ourselves so a pending ConnectNamedPipe returns, then drain.
    UniqueHandle wake(WrapHandle(::CreateFileW(name_.c_str(), GENERIC_READ | GENERIC_WRITE, 0, nullptr,
                                               OPEN_EXISTING, 0, nullptr)));
    if (acceptThread_.joinable()) acceptThread_.join();

    std::vector<std::shared_ptr<Connection>> remaining;
    {
        std::lock_guard lock(clientsMutex_);
        for (auto& [_, client] : clients_) remaining.push_back(client);
        clients_.clear();
    }
    for (auto& client : remaining) client->Close();
    if (first_ != INVALID_HANDLE_VALUE) {
        ::CloseHandle(first_);
        first_ = INVALID_HANDLE_VALUE;
    }
    return {};
}

uint32_t PipeServer::connectionCount() const { return connections_; }

void PipeServer::AcceptLoop() {
    HANDLE instance = INVALID_HANDLE_VALUE;
    for (;;) {
        if (instance == INVALID_HANDLE_VALUE) {
            instance = ::CreateNamedPipeW(name_.c_str(), PIPE_ACCESS_DUPLEX,
                                          PIPE_TYPE_BYTE | PIPE_READMODE_BYTE | PIPE_WAIT,
                                          PIPE_UNLIMITED_INSTANCES,
                                          static_cast<DWORD>(wire::kMaxFrameBytes),
                                          static_cast<DWORD>(wire::kMaxFrameBytes), 0, nullptr);
            if (instance == INVALID_HANDLE_VALUE) {
                SX_ERROR("ipc", "CreateNamedPipe failed: " + Win32Text(::GetLastError()));
                break;
            }
        }

        const BOOL connected = ::ConnectNamedPipe(instance, nullptr);
        const DWORD error = connected ? ERROR_SUCCESS : ::GetLastError();
        if (connected || error == ERROR_PIPE_CONNECTED || error == ERROR_NO_DATA) {
            auto connection = std::make_shared<Connection>(WrapHandle(instance), nextClientId_++);
            instance = INVALID_HANDLE_VALUE;  // owned by the connection now
            {
                std::lock_guard lock(clientsMutex_);
                clients_[connection->id()] = connection;
            }
            std::thread([this, connection] { ServeClient(connection); }).detach();
            if (!running_) break;
            continue;
        }

        ::CloseHandle(instance);
        instance = INVALID_HANDLE_VALUE;
        SX_WARN("ipc", "ConnectNamedPipe failed: " + Win32Text(error));
        if (!running_) break;
    }
    if (instance != INVALID_HANDLE_VALUE) ::CloseHandle(instance);
}

void PipeServer::ServeClient(std::shared_ptr<Connection> connection) {
    const uint64_t id = connection->id();
    ++connections_;
    SX_DEBUG("ipc", "client " + std::to_string(id) + " attached");

    for (;;) {
        auto frame = ReadFrame(connection->handle());
        if (!frame.ok()) {
            SX_DEBUG("ipc", "client " + std::to_string(id) + " detached: " + frame.status().message);
            break;
        }
        if (frame.value().type == msg::FrameType::Subscribe) {
            connection->setSubscriber(true);
            continue;
        }
        const bool shuttingDown = frame.value().type == msg::FrameType::Shutdown;

        msg::Frame reply;
        const Status status = handler_ ? handler_(frame.value(), reply) : OkStatus();
        if (!status.ok()) {
            // Even a failed call must answer, otherwise the caller blocks.
            if (reply.type == msg::FrameType::Invalid) reply.type = frame.value().type;
            reply.errorCode = static_cast<uint32_t>(status.code);
            reply.errorText = status.message;
        }
        if (reply.type != msg::FrameType::Invalid) {
            reply.seq = frame.value().seq;
            reply.replyTo = frame.value().seq;
            if (!connection->Send(reply).ok()) break;
        }
        if (shuttingDown) break;
    }

    connection->Close();
    --connections_;
    {
        std::lock_guard lock(clientsMutex_);
        clients_.erase(id);
    }
}

// ---------------------------------------------------------------------------
// Client (synchronous request/response)
// ---------------------------------------------------------------------------

PipeClient::PipeClient() = default;

PipeClient::~PipeClient() { Close(); }

Status PipeClient::Connect(const std::wstring& name, uint32_t timeoutMs) {
    Close();
    const ULONGLONG deadline = ::GetTickCount64() + timeoutMs;
    for (;;) {
        HANDLE pipe = ::CreateFileW(name.c_str(), GENERIC_READ | GENERIC_WRITE, 0, nullptr,
                                    OPEN_EXISTING, 0, nullptr);
        if (pipe != INVALID_HANDLE_VALUE) {
            pipe_ = pipe;
            return {};
        }
        const DWORD error = ::GetLastError();
        if (error != ERROR_PIPE_BUSY && error != ERROR_FILE_NOT_FOUND) {
            return SX_WINFAIL_ERR("CreateFile(pipe)", error);
        }
        if (::GetTickCount64() >= deadline) {
            return Fail(Code::PipeUnavailable, "no server on " + ToUtf8(name));
        }
        ::WaitNamedPipeW(name.c_str(), 100);
    }
}

void PipeClient::Close() {
    if (pipe_ != INVALID_HANDLE_VALUE) {
        ::CloseHandle(pipe_);
        pipe_ = INVALID_HANDLE_VALUE;
    }
}

Status PipeClient::Send(const msg::Frame& frame) {
    if (!connected()) return Fail(Code::PipeUnavailable, "not connected");
    return WriteFrame(pipe_, frame);
}

Status PipeClient::Hello(const std::string& client, const std::string& version) {
    msg::Hello hello;
    hello.client = client;
    hello.clientVersion = version;
    hello.protocol = 1;

    msg::Frame request = msg::Make(msg::FrameType::Hello, NextSeq(), hello);
    auto reply = Call(request);
    if (!reply.ok()) return reply.status();
    if (reply.value().type != msg::FrameType::HelloAck) {
        return Fail(Code::ProtocolViolation, "expected HelloAck");
    }
    msg::HelloAck ack;
    if (!msg::Decode(reply.value().payload, ack)) {
        return Fail(Code::ProtocolViolation, "bad HelloAck");
    }
    sessionId_ = ack.sessionId;
    return {};
}

Result<msg::Frame> PipeClient::Call(const msg::Frame& request, uint32_t timeoutMs) {
    if (!connected()) return Fail(Code::PipeUnavailable, "not connected");
    if (auto sent = Send(request); !sent.ok()) return sent;

    const ULONGLONG deadline = ::GetTickCount64() + timeoutMs;
    for (;;) {
        auto frame = ReadFrame(pipe_, 100);
        if (frame.ok() && frame.value().replyTo == request.seq) return frame;
        if (::GetTickCount64() >= deadline) {
            return Fail(Code::Timeout, "no reply to " + std::string(msg::FrameTypeName(request.type)));
        }
    }
}

void PipeServer::Broadcast(const msg::Frame& frame, bool onlySubscribers) {
    std::vector<std::shared_ptr<Connection>> targets;
    {
        std::lock_guard lock(clientsMutex_);
        for (auto& [_, client] : clients_) {
            if (!onlySubscribers || client->subscriber()) targets.push_back(client);
        }
    }
    for (auto& target : targets) target->Send(frame);
}

}  // namespace sx

