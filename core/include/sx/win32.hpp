#pragma once
// Win32 glue: RAII handles, string conversion, error text.
// All game/OS resources travel through UniqueHandle so nothing leaks on the
// error paths that Phase 1 depends on (fail-loud shape checks).
#ifndef WIN32_LEAN_AND_MEAN
#define WIN32_LEAN_AND_MEAN
#endif
#ifndef NOMINMAX
#define NOMINMAX
#endif
#include <windows.h>

#include <memory>
#include <string>
#include <string_view>
#include <utility>

#include "sx/result.hpp"

namespace sx {

struct HandleCloser {
    void operator()(HANDLE h) const noexcept {
        if (h && h != INVALID_HANDLE_VALUE) ::CloseHandle(h);
    }
};

using UniqueHandle = std::unique_ptr<void, HandleCloser>;

inline UniqueHandle WrapHandle(HANDLE h) { return UniqueHandle(h, HandleCloser{}); }

std::string ToUtf8(std::wstring_view text);
std::wstring ToUtf16(std::string_view text);
std::string Win32Text(DWORD error);
/** Last-error as a Status, with the failing operation and file/line. */
Status Win32Fail(const char* what, DWORD error, const char* file, int line);
#define SX_WINFAIL(what) ::sx::Win32Fail((what), ::GetLastError(), __FILE__, __LINE__)
#define SX_WINFAIL_ERR(what, err) ::sx::Win32Fail((what), (err), __FILE__, __LINE__)

/** UTF-8 <-> UTF-16 with an explicit failure Status instead of silent loss. */
Result<std::wstring> ToUtf16Checked(std::string_view utf8);

/** True when the process token is elevated (used for the service step only,
 *  the UI/feature path never needs it). */
bool IsElevated();

/** Long-path-safe join + existence helpers shared by setup/restore. */
std::wstring LongPath(const std::wstring& path);
bool FileExists(const std::wstring& path);
bool DirExists(const std::wstring& path);

std::string GetEnvUtf8(const wchar_t* name);

}  // namespace sx
