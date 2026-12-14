#pragma once
// Append-only journal. Written *before* every mutating setup step, so a crash
// mid-setup still replays to stock. Restore walks it in reverse.
//
// On-disk format: one JSON object per line (state.journal). JSONL is chosen over
// binary so a user can eyeball the file with Notepad after a failure.
#include <cstdint>
#include <mutex>
#include <string>
#include <vector>

#include "sx/result.hpp"

namespace sx {

enum class JournalOp : uint8_t {
    DirCreate,
    FileBackup,      // file copied to backup\ before being replaced
    FileReplace,     // original file bytes saved under .orig alongside
    FileCreate,      // shim/pack written where nothing existed
    RegistryValue,   // value backed up, then written
    ServiceRegister,
    ServiceStart,
    CertStage,
};

const char* JournalOpName(JournalOp op) noexcept;
bool ParseJournalOp(std::string_view name, JournalOp& out);

struct JournalEntry {
    uint64_t seq = 0;
    std::string utc;
    JournalOp op = JournalOp::FileCreate;
    std::string target;        // path or registry value name
    std::string backupPath;    // empty when nothing to restore
    std::string beforeHash;    // hex; empty when target did not exist
    std::string afterHash;     // hex of the bytes we wrote
    std::string note;
    bool done = false;         // flipped once the action succeeded
    bool restored = false;     // flipped by a successful restore pass
};

class Journal {
public:
    /** Opens (creating if needed) the journal at `path`; locks it for the
     *  setup session. Two setups may not share a journal. */
    static Result<Journal> Open(const std::wstring& path);

    /** Appends an intent and returns the assigned sequence number. Call before
     *  performing the mutation. */
    Result<uint64_t> Append(JournalOp op, std::string target, std::string backupPath,
                            std::string beforeHash, std::string afterHash, std::string note);

    /** Marks a previously appended entry as completed (or failed). */
    Status Complete(uint64_t seq, bool success);
    Status MarkRestored(uint64_t seq);

    /** Entries in reverse append order, optionally skipping completed ones. */
    Result<std::vector<JournalEntry>> LoadReverse(bool onlyUndone = false) const;
    Result<std::vector<JournalEntry>> LoadAll() const;

    /** Splits done entries into survivors (still applied) + undone (to roll back)
     *  and rewrites the file, dropping fully restored records. */
    Status Compact();

    const std::wstring& path() const noexcept { return path_; }
    uint64_t nextSeq() const noexcept { return nextSeq_; }

private:
    Journal(std::wstring path, uint64_t nextSeq) : path_(std::move(path)), nextSeq_(nextSeq) {}
    Status AppendRaw(const JournalEntry& entry);

    std::wstring path_;
    uint64_t nextSeq_ = 1;
    mutable std::mutex mutex_;

public:
    // std::mutex is not movable; a moved-from journal simply gets a fresh lock.
    Journal(Journal&& other) noexcept
        : path_(std::move(other.path_)), nextSeq_(other.nextSeq_) {}
    Journal& operator=(Journal&& other) noexcept {
        path_ = std::move(other.path_);
        nextSeq_ = other.nextSeq_;
        return *this;
    }
    Journal(const Journal&) = delete;
    Journal& operator=(const Journal&) = delete;
};

/** Test-only path override so self-tests never touch the real journal. */
std::wstring DefaultJournalPath();

}  // namespace sx
