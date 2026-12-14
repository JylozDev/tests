#include "sx/result.hpp"

namespace sx {

const char* CodeName(Code code) noexcept {
    switch (code) {
        case Code::Ok: return "OK";
        case Code::Unknown: return "UNKNOWN";
        case Code::NotFound: return "NOT_FOUND";
        case Code::InvalidArgument: return "INVALID_ARGUMENT";
        case Code::ShapeChanged: return "SHAPE_CHANGED";
        case Code::AccessDenied: return "ACCESS_DENIED";
        case Code::Io: return "IO";
        case Code::Timeout: return "TIMEOUT";
        case Code::ProtocolViolation: return "PROTOCOL_VIOLATION";
        case Code::PipeUnavailable: return "PIPE_UNAVAILABLE";
        case Code::AlreadyExists: return "ALREADY_EXISTS";
        case Code::NotSupported: return "NOT_SUPPORTED";
        case Code::ChecksumMismatch: return "CHECKSUM_MISMATCH";
        case Code::Cancelled: return "CANCELLED";
        case Code::Platform: return "PLATFORM";
    }
    return "?";
}

}  // namespace sx
