#include "sx/setup.hpp"

#include <windows.h>

#include "sx/log.hpp"
#include "sx/paths.hpp"
#include "sx/probe.hpp"
#include "sx/sha256.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {
namespace {

bool LooksLikeProxy(const std::wstring& dll) {
    // The proxy carries our marker string; the real SDK does not.
    UniqueHandle file(::CreateFileW(LongPath(dll).c_str(), GENERIC_READ,
                                    FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_EXISTING,
                                    FILE_ATTRIBUTE_NORMAL, nullptr),
                      HandleCloser{});
    if (file.get() == INVALID_HANDLE_VALUE) return false;
    LARGE_INTEGER size{};
    if (!::GetFileSizeEx(file.get(), &size)) return false;
    if (size.QuadPart > 4 * 1024 * 1024) return false;  // the stub build is small
    std::string body(static_cast<size_t>(size.QuadPart), '\0');
    DWORD got = 0;
    if (!::ReadFile(file.get(), body.data(), static_cast<DWORD>(body.size()), &got, nullptr)) {
        return false;
    }
    body.resize(got);
    return body.find("singularityx+eac-emulation") != std::string::npos;
}

Status CopyBytes(const std::wstring& from, const std::wstring& to) {
    UniqueHandle src(::CreateFileW(LongPath(from).c_str(), GENERIC_READ,
                                   FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_EXISTING,
                                   FILE_ATTRIBUTE_NORMAL, nullptr),
                     HandleCloser{});
    if (!src) return SX_WINFAIL("CreateFile(source)");
    UniqueHandle dst(::CreateFileW(LongPath(to).c_str(), GENERIC_WRITE, 0, nullptr, CREATE_ALWAYS,
                                   FILE_ATTRIBUTE_NORMAL, nullptr),
                     HandleCloser{});
    if (!dst) return SX_WINFAIL("CreateFile(destination)");

    std::vector<uint8_t> buffer(1 << 16);
    for (;;) {
        DWORD got = 0;
        if (!::ReadFile(src.get(), buffer.data(), static_cast<DWORD>(buffer.size()), &got, nullptr)) {
            return SX_WINFAIL("ReadFile(copy)");
        }
        if (got == 0) break;
        DWORD put = 0;
        if (!::WriteFile(dst.get(), buffer.data(), got, &put, nullptr) || put != got) {
            return SX_WINFAIL("WriteFile(copy)");
        }
    }
    ::FlushFileBuffers(dst.get());
    return {};
}

}  // namespace

std::wstring ProxySourcePath() { return JoinPath(ExeDir(), L"EOSSDK-Win64-Shipping.dll"); }

bool ProxyInstalled(const GameLayout& layout) {
    if (layout.eosSdkPath.empty()) return false;
    return LooksLikeProxy(layout.eosSdkPath);
}

Result<ArmResult> ArmInstall(const GameLayout& layout, const std::wstring& proxyDll, Journal& journal) {
    if (layout.eosSdkPath.empty()) return Fail(Code::NotFound, "no EOS SDK resolved for this install");
    if (!FileExists(proxyDll)) {
        return Fail(Code::NotFound, "proxy dll missing beside the exe", ToUtf8(proxyDll));
    }
    if (ProxyInstalled(layout)) {
        return Fail(Code::AlreadyExists, "proxy already installed", ToUtf8(layout.eosSdkPath));
    }

    ProbeScope scope(msg::ProbeKind::Registry, "sx-core", "ArmInstall", ToUtf8(layout.eosSdkPath));

    auto backupDir = BackupDirFor(layout.fingerprint.packKey());
    if (!backupDir.ok()) return backupDir.status();
    const std::wstring backup = JoinPath(backupDir.value(), L"EOSSDK-Win64-Shipping.dll.orig");

    auto original = HashFile(layout.eosSdkPath);
    if (!original.ok()) return original.status();
    auto proxyHash = HashFile(proxyDll);
    if (!proxyHash.ok()) return proxyHash.status();

    auto copyBackup = CopyBytes(layout.eosSdkPath, backup);  // 1. keep the original bytes
    if (!copyBackup.ok()) return copyBackup;

    // 2. journal the replacement, then perform it
    auto seq = journal.Append(JournalOp::FileReplace, ToUtf8(layout.eosSdkPath), ToUtf8(backup),
                              original.value().hex(), proxyHash.value().hex(),
                              "eos proxy installed");
    if (!seq.ok()) return seq.status();

    auto written = CopyBytes(proxyDll, layout.eosSdkPath);
    if (!written.ok()) {
        journal.Complete(seq.value(), false);
        return written;
    }
    journal.Complete(seq.value(), true);

    SX_INFO("setup", "armed " + ToUtf8(layout.eosSdkPath) + " (backup " + ToUtf8(backup) + ")");
    scope.SetReturned("armed", true);

    ArmResult result;
    result.buildKey = layout.fingerprint.packKey();
    result.operations = 1;
    result.backupDir = ToUtf8(backupDir.value());
    return result;
}

Result<RestoreResult> RestoreInstall(Journal& journal) {
    auto entries = journal.LoadReverse(false);
    if (!entries.ok()) return entries.status();

    ProbeScope scope(msg::ProbeKind::Registry, "sx-core", "RestoreInstall", "reverse replay");
    RestoreResult result;

    for (const auto& entry : entries.value()) {
        if (entry.restored) continue;
        if (!entry.done) {
            ++result.skipped;  // intent existed but the action never completed
            continue;
        }
        const std::wstring target = ToUtf16(entry.target);

        if (entry.op == JournalOp::FileReplace) {
            auto current = HashFile(target);  // byte-compare: revert only what we wrote
            if (!current.ok()) {
                ++result.conflicts;
                SX_WARN("setup", "target missing during restore: " + entry.target);
                continue;
            }
            if (!entry.afterHash.empty() && current.value().hex() != entry.afterHash) {
                ++result.conflicts;
                SX_WARN("setup", "target changed since arm, skipping: " + entry.target);
                continue;
            }
            auto restore = CopyBytes(ToUtf16(entry.backupPath), target);
            if (!restore.ok()) {
                ++result.conflicts;
                SX_WARN("setup", "restore copy failed: " + restore.message);
                continue;
            }
            journal.MarkRestored(entry.seq);
            ++result.restored;
        } else if (entry.op == JournalOp::FileCreate) {
            if (FileExists(target) && ::DeleteFileW(LongPath(target).c_str())) {
                journal.MarkRestored(entry.seq);
                ++result.restored;
            }
        } else {
            journal.MarkRestored(entry.seq);  // nothing to undo for this op class yet
        }
    }

    scope.SetReturned("restored " + std::to_string(result.restored), result.conflicts == 0);
    if (result.restored) journal.Compact();
    return result;
}

}  // namespace sx

