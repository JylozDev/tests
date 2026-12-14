#pragma once
// Filesystem layout of the product itself. Every mutable byte lives under
// %LOCALAPPDATA%\SingularityX so setup is per-user and fully removable.
#include <string>
#include <vector>

#include "sx/result.hpp"

namespace sx {

struct DirPaths {
    std::wstring root;      // %LOCALAPPDATA%\SingularityX
    std::wstring state;     // journal, status, session
    std::wstring logs;
    std::wstring backup;    // backup\<build>\...
    std::wstring data;      // signature/offset packs (machine cache)
};

/** Exe directory — packs are also read from a \data folder beside the binary. */
std::wstring ExeDir();

Result<DirPaths> ResolveDirs();
Result<DirPaths> EnsureDirs();

Result<std::wstring> EnsureDir(const std::wstring& path);
Result<bool> FileExistsChecked(const std::wstring& path);

std::wstring JoinPath(const std::wstring& base, const std::wstring& leaf);
std::wstring JoinPath(const std::wstring& base, const std::wstring& mid, const std::wstring& leaf);

/** Normalised UTF-8 key for byte-compare/restore matching. */
std::string NormalisedKey(const std::wstring& path);

/** Backup directory for a specific build hash. */
Result<std::wstring> BackupDirFor(const std::string& buildHash);

/** data\ file beside the exe, then the machine cache. */
std::vector<std::wstring> DataCandidates(const std::wstring& leaf);

}  // namespace sx
