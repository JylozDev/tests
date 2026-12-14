#include "sx/journal.hpp"

#include <algorithm>
#include <cstdio>

#include "sx/paths.hpp"
#include "sx/strings.hpp"
#include "sx/win32.hpp"

namespace sx {
namespace {

std::string Escaped(std::string_view text) {
    std::string out;
    out.reserve(text.size() + 8);
    for (char c : text) {
        switch (c) {
            case '"': out += "\\\""; break;
            case '\\': out += "\\\\"; break;
            case '\n': out += "\\n"; break;
            case '\r': out += "\\r"; break;
            case '\t': out += "\\t"; break;
            default: out += c;
        }
    }
    return out;
}

std::string Unescaped(std::string_view text) {
    std::string out;
    out.reserve(text.size());
    for (size_t i = 0; i < text.size(); ++i) {
        if (text[i] == '\\' && i + 1 < text.size()) {
            const char next = text[++i];
            out += next == 'n' ? '\n' : next == 'r' ? '\r' : next == 't' ? '\t' : next;
        } else {
            out += text[i];
        }
    }
    return out;
}

/** Minimal extraction of a JSON string/number value for a known key. */
bool ExtractRaw(std::string_view line, std::string_view key, std::string& value) {
    const std::string needle = "\"" + std::string(key) + "\":";
    const size_t at = line.find(needle);
    if (at == std::string_view::npos) return false;
    size_t pos = at + needle.size();
    while (pos < line.size() && line[pos] == ' ') ++pos;
    if (pos >= line.size()) return false;
    if (line[pos] == '"') {
        const size_t close = line.find('"', pos + 1);
        if (close == std::string_view::npos) return false;
        value = Unescaped(line.substr(pos + 1, close - pos - 1));
        return true;
    }
    size_t end = pos;
    while (end < line.size() && line[end] != ',' && line[end] != '}') ++end;
    value = std::string(Trim(line.substr(pos, end - pos)));
    return !value.empty();
}

bool ExtractBool(std::string_view line, std::string_view key, bool fallback) {
    std::string raw;
    if (!ExtractRaw(line, key, raw)) return fallback;
    return raw == "true" || raw == "1";
}

bool ParseLine(std::string_view line, JournalEntry& entry) {
    std::string op, seq;
    if (!ExtractRaw(line, "op", op) || !ParseJournalOp(op, entry.op)) return false;
    if (!ExtractRaw(line, "seq", seq)) return false;
    try {
        entry.seq = std::stoull(seq);
    } catch (...) {
        return false;
    }
    ExtractRaw(line, "utc", entry.utc);
    ExtractRaw(line, "target", entry.target);
    ExtractRaw(line, "backup", entry.backupPath);
    ExtractRaw(line, "before", entry.beforeHash);
    ExtractRaw(line, "after", entry.afterHash);
    ExtractRaw(line, "note", entry.note);
    entry.done = ExtractBool(line, "done", false);
    entry.restored = ExtractBool(line, "restored", false);
    return true;
}

}  // namespace

const char* JournalOpName(JournalOp op) noexcept {
    switch (op) {
        case JournalOp::DirCreate: return "DirCreate";
        case JournalOp::FileBackup: return "FileBackup";
        case JournalOp::FileReplace: return "FileReplace";
        case JournalOp::FileCreate: return "FileCreate";
        case JournalOp::RegistryValue: return "RegistryValue";
        case JournalOp::ServiceRegister: return "ServiceRegister";
        case JournalOp::ServiceStart: return "ServiceStart";
        case JournalOp::CertStage: return "CertStage";
    }
    return "?";
}

bool ParseJournalOp(std::string_view name, JournalOp& out) {
    for (auto op : {JournalOp::DirCreate, JournalOp::FileBackup, JournalOp::FileReplace,
                    JournalOp::FileCreate, JournalOp::RegistryValue, JournalOp::ServiceRegister,
                    JournalOp::ServiceStart, JournalOp::CertStage}) {
        if (IEquals(name, JournalOpName(op))) {
            out = op;
            return true;
        }
    }
    return false;
}

Result<Journal> Journal::Open(const std::wstring& path) {
    const size_t slash = path.find_last_of(L"\\/");
    if (slash != std::wstring::npos) {
        if (auto created = EnsureDir(path.substr(0, slash)); !created.ok()) return created.status();
    }

    // Sequence continues past anything on disk so a resumed session stays
    // monotonic across a crash.
    uint64_t next = 1;
    {
        Journal probe(path, 1);
        if (auto entries = probe.LoadAll(); entries.ok()) {
            for (const auto& entry : entries.value()) next = std::max(next, entry.seq + 1);
        }
    }
    Journal journal(path, next);

    UniqueHandle file(::CreateFileW(LongPath(path).c_str(), FILE_APPEND_DATA,
                                    FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_ALWAYS,
                                    FILE_ATTRIBUTE_NORMAL, nullptr),
                      HandleCloser{});
    if (file.get() == INVALID_HANDLE_VALUE) return SX_WINFAIL("CreateFile(journal)");

    const std::string header = "{\"op\":\"DirCreate\",\"seq\":0,\"utc\":\"" + NowIso8601() +
                               "\",\"target\":\"\",\"note\":\"session start\"}\r\n";
    DWORD written = 0;
    ::WriteFile(file.get(), header.data(), static_cast<DWORD>(header.size()), &written, nullptr);
    return journal;
}

Status Journal::AppendRaw(const JournalEntry& entry) {
    UniqueHandle file(::CreateFileW(LongPath(path_).c_str(), FILE_APPEND_DATA,
                                    FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_ALWAYS,
                                    FILE_ATTRIBUTE_NORMAL, nullptr),
                      HandleCloser{});
    if (file.get() == INVALID_HANDLE_VALUE) return SX_WINFAIL("CreateFile(journal append)");

    char seq[32];
    std::snprintf(seq, sizeof(seq), "%llu", static_cast<unsigned long long>(entry.seq));
    std::string line = "{\"seq\":" + std::string(seq);
    line += ",\"utc\":\"" + Escaped(entry.utc) + "\"";
    line += ",\"op\":\"" + std::string(JournalOpName(entry.op)) + "\"";
    line += ",\"target\":\"" + Escaped(entry.target) + "\"";
    line += ",\"backup\":\"" + Escaped(entry.backupPath) + "\"";
    line += ",\"before\":\"" + Escaped(entry.beforeHash) + "\"";
    line += ",\"after\":\"" + Escaped(entry.afterHash) + "\"";
    line += ",\"note\":\"" + Escaped(entry.note) + "\"";
    line += std::string(",\"done\":") + (entry.done ? "true" : "false");
    line += std::string(",\"restored\":") + (entry.restored ? "true" : "false");
    line += "}\r\n";

    DWORD written = 0;
    if (!::WriteFile(file.get(), line.data(), static_cast<DWORD>(line.size()), &written, nullptr)) {
        return SX_WINFAIL("WriteFile(journal)");
    }
    ::FlushFileBuffers(file.get());
    return {};
}

Result<uint64_t> Journal::Append(JournalOp op, std::string target, std::string backupPath,
                                 std::string beforeHash, std::string afterHash, std::string note) {
    std::lock_guard lock(mutex_);
    JournalEntry entry;
    entry.seq = nextSeq_;
    entry.utc = NowIso8601();
    entry.op = op;
    entry.target = std::move(target);
    entry.backupPath = std::move(backupPath);
    entry.beforeHash = std::move(beforeHash);
    entry.afterHash = std::move(afterHash);
    entry.note = std::move(note);
    if (auto status = AppendRaw(entry); !status.ok()) return status;
    ++nextSeq_;
    return entry.seq;
}

Status Journal::Complete(uint64_t seq, bool success) {
    std::lock_guard lock(mutex_);
    auto entries = LoadAll();
    if (!entries.ok()) return entries.status();
    for (auto& entry : entries.value()) {
        if (entry.seq != seq) continue;
        entry.done = success;
        return AppendRaw(entry);  // last writer wins on replay
    }
    return Fail(Code::NotFound, "journal entry not found");
}

Status Journal::MarkRestored(uint64_t seq) {
    std::lock_guard lock(mutex_);
    auto entries = LoadAll();
    if (!entries.ok()) return entries.status();
    for (auto& entry : entries.value()) {
        if (entry.seq != seq) continue;
        entry.restored = true;
        return AppendRaw(entry);
    }
    return Fail(Code::NotFound, "journal entry not found");
}

Result<std::vector<JournalEntry>> Journal::LoadAll() const {
    UniqueHandle file(::CreateFileW(LongPath(path_).c_str(), GENERIC_READ,
                                    FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_EXISTING,
                                    FILE_ATTRIBUTE_NORMAL, nullptr),
                      HandleCloser{});
    if (file.get() == INVALID_HANDLE_VALUE) {
        const DWORD error = ::GetLastError();
        if (error == ERROR_FILE_NOT_FOUND) return std::vector<JournalEntry>{};
        return SX_WINFAIL_ERR("CreateFile(journal read)", error);
    }

    std::string body;
    char chunk[8192];
    for (;;) {
        DWORD got = 0;
        if (!::ReadFile(file.get(), chunk, sizeof(chunk), &got, nullptr)) return SX_WINFAIL("ReadFile");
        if (got == 0) break;
        body.append(chunk, got);
    }

    std::vector<JournalEntry> merged;
    for (auto line : SplitView(body, '\n')) {
        if (Trim(line).empty()) continue;
        JournalEntry entry;
        if (!ParseLine(line, entry)) continue;
        bool replaced = false;
        for (auto& existing : merged) {
            if (existing.seq != entry.seq) continue;
            existing = entry;
            replaced = true;
            break;
        }
        if (!replaced) merged.push_back(entry);
    }
    std::sort(merged.begin(), merged.end(),
              [](const JournalEntry& a, const JournalEntry& b) { return a.seq < b.seq; });
    return merged;
}

Result<std::vector<JournalEntry>> Journal::LoadReverse(bool onlyUndone) const {
    auto entries = LoadAll();
    if (!entries.ok()) return entries.status();
    std::vector<JournalEntry> reversed;
    for (auto it = entries.value().rbegin(); it != entries.value().rend(); ++it) {
        if (onlyUndone && (it->done || it->restored)) continue;
        reversed.push_back(*it);
    }
    return reversed;
}

Status Journal::Compact() {
    std::lock_guard lock(mutex_);
    auto entries = LoadAll();
    if (!entries.ok()) return entries.status();

    const std::wstring temp = path_ + L".tmp";
    std::vector<JournalEntry> keep;
    for (const auto& entry : entries.value()) {
        if (!entry.restored) keep.push_back(entry);
    }
    {
        UniqueHandle file(::CreateFileW(LongPath(temp).c_str(), GENERIC_WRITE, 0, nullptr,
                                        CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr),
                          HandleCloser{});
        if (file.get() == INVALID_HANDLE_VALUE) return SX_WINFAIL("CreateFile(journal compact)");
        std::string body;
        for (const auto& entry : keep) {
            char seq[32];
            std::snprintf(seq, sizeof(seq), "%llu", static_cast<unsigned long long>(entry.seq));
            body += "{\"seq\":" + std::string(seq) + ",\"utc\":\"" + Escaped(entry.utc) +
                    "\",\"op\":\"" + JournalOpName(entry.op) + "\",\"target\":\"" +
                    Escaped(entry.target) + "\",\"backup\":\"" + Escaped(entry.backupPath) +
                    "\",\"before\":\"" + Escaped(entry.beforeHash) + "\",\"after\":\"" +
                    Escaped(entry.afterHash) + "\",\"note\":\"" + Escaped(entry.note) +
                    "\",\"done\":true,\"restored\":false}\r\n";
        }
        DWORD written = 0;
        ::WriteFile(file.get(), body.data(), static_cast<DWORD>(body.size()), &written, nullptr);
        ::FlushFileBuffers(file.get());
    }
    if (!::MoveFileExW(LongPath(temp).c_str(), LongPath(path_).c_str(),
                       MOVEFILE_REPLACE_EXISTING | MOVEFILE_WRITE_THROUGH)) {
        return SX_WINFAIL("MoveFileEx(journal compact)");
    }
    return {};
}

std::wstring DefaultJournalPath() {
    auto dirs = ResolveDirs();
    if (!dirs.ok()) return L"state.journal";
    return JoinPath(dirs.value().state, L"state.journal");
}

}  // namespace sx
