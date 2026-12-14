#pragma once
// Singularity-X — status/result primitives.
// Deliberately std::expected-free: the reference toolset builds with /std:c++20,
// where std::expected is not exposed (it is C++23). Same ergonomics, no /latest.
#include <string>
#include <utility>
#include <optional>

namespace sx {

enum class Code : int {
    Ok = 0,
    Unknown,
    NotFound,
    InvalidArgument,
    ShapeChanged,
    AccessDenied,
    Io,
    Timeout,
    ProtocolViolation,
    PipeUnavailable,
    AlreadyExists,
    NotSupported,
    ChecksumMismatch,
    Cancelled,
    Platform,
};

const char* CodeName(Code code) noexcept;

struct Status {
    Code code = Code::Ok;
    std::string message;
    std::string detail;   // machine-readable diagnostics, multi-line allowed

    Status() = default;
    Status(Code c, std::string msg) : code(c), message(std::move(msg)) {}
    Status(Code c, std::string msg, std::string det)
        : code(c), message(std::move(msg)), detail(std::move(det)) {}

    bool ok() const noexcept { return code == Code::Ok; }
    explicit operator bool() const noexcept { return ok(); }
};

inline Status OkStatus() { return {}; }
inline Status Fail(Code c, std::string msg) { return Status(c, std::move(msg)); }
inline Status Fail(Code c, std::string msg, std::string det) { return Status(c, std::move(msg), std::move(det)); }

template <typename T>
class Result {
public:
    Result(T value) : value_(std::move(value)) {}
    Result(Status status) : status_(std::move(status)) {}

    bool ok() const noexcept { return status_.ok(); }
    explicit operator bool() const noexcept { return ok(); }

    T& value() noexcept { return *value_; }
    const T& value() const noexcept { return *value_; }
    T value_or(T fallback) const { return value_ ? *value_ : std::move(fallback); }
    const Status& status() const noexcept { return status_; }

private:
    std::optional<T> value_;
    Status status_;
};

}  // namespace sx
