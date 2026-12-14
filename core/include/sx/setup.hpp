#pragma once
// Arm / restore of the install. Every mutation is journalled *before* it happens
// and reverse-replayed with a byte-compare, so a crash or a patch cannot leave
// the install half-shimmed.
#include <string>

#include "sx/buildhash.hpp"
#include "sx/discovery.hpp"
#include "sx/journal.hpp"
#include "sx/result.hpp"

namespace sx {

struct ArmResult {
    std::string buildKey;
    size_t operations = 0;
    std::string backupDir;
};

/** Installs the EOS proxy over the live SDK dll (original kept as *_orig). */
Result<ArmResult> ArmInstall(const GameLayout& layout, const std::wstring& proxyDll, Journal& journal);

struct RestoreResult {
    size_t restored = 0;
    size_t skipped = 0;
    size_t conflicts = 0;
};

/** Reverts journalled changes in reverse order. Conflicts (target bytes differ
 *  from what we wrote) are reported, not silently overwritten. */
Result<RestoreResult> RestoreInstall(Journal& journal);

/** True when the proxy is currently installed (probe by its marker export). */
bool ProxyInstalled(const GameLayout& layout);

/** Path of the proxy dll shipped beside the current executable. */
std::wstring ProxySourcePath();

}  // namespace sx
