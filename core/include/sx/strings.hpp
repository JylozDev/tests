#pragma once
// Small string toolbox. Kept dependency-free and allocation-light: the discovery
// and journal paths run on every launch and inside restore.
#include <cstdint>
#include <string>
#include <string_view>
#include <vector>

namespace sx {

std::string ToLowerAscii(std::string_view text);
bool IEquals(std::string_view a, std::string_view b);
bool StartsWithI(std::string_view text, std::string_view prefix);
bool EndsWithI(std::string_view text, std::string_view suffix);
std::string_view Trim(std::string_view text);

std::vector<std::string_view> SplitView(std::string_view text, char separator);
std::vector<std::string> Split(std::string_view text, char separator);
std::string Join(const std::vector<std::string>& parts, std::string_view separator);

void ReplaceAll(std::string& text, std::string_view from, std::string_view to);

std::string HexEncode(const uint8_t* data, size_t size);
std::string HexEncode(std::string_view data);
bool HexDecode(std::string_view hex, std::vector<uint8_t>& out);

/** Lowercase RFC-4122 v4 from BCryptGenRandom (no CRT rand seeding games). */
std::string Uuid4();

/** ISO-8601 UTC, millisecond precision, for log/journal timestamps. */
std::string NowIso8601();

/** FNV-1a 64 — cheap stable keys for map lookups, never for integrity. */
uint64_t Fnv1a64(std::string_view text);

/** Case-insensitive/normalised comparison key for paths (restore matching). */
std::string PathKey(const std::string& path);

}  // namespace sx
