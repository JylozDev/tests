# Threat Model

Scope: what Singularity-X must survive, and what it explicitly does not defend
against. Reviewed at every phase boundary.

## Assets

| Asset | Why it matters |
|---|---|
| Game install (exe, `EOSSDK` dll, `EasyAntiCheat/`) | EAC hashes these; a stale shim is a ban |
| Kernel-visible state (services, registry keys) | EAC EOS probes them during boot |
| Session handle discipline | extra handles are observable via handle table scans |
| User state (`%LOCALAPPDATA%\SingularityX`) | holds backups and the journal |

## Adversaries

1. **EAC-EOS user-mode service** — probes the client, hashes modules, checks the
   driver presence and the launch argument string.
2. **EOS SDK inside the game** — calls auth/lobby/session exports and validates
   the returned payload shapes.
3. **Game patch** — moves RVAs, renames binaries, changes the ACF; breaks
   assumptions silently.
4. **Other overlays / antivirus** — hook the same `Present`, block file writes.

Not in scope: kernel-mode anti-cheat, hardware bans, server-side statistical
detection.

## Threats and mitigations (Phase 1 subset)

| # | Threat | Mitigation | Phase |
|---|---|---|---|
| T1 | Client boots the real EAC bootstrap and installs `_EOS.sys` | Launcher starts the shipping exe directly, never `EasyAntiCheat_EOS_Setup.exe` | 1 |
| T2 | EAC probes `\\.\pipe\...` and expects the driver service | Service stub answers probes on the expected intervals | 3 |
| T3 | Game patch moves offsets | Signature-scan resolution + pack keyed by header hash, unknown build degrades to no-feature mode | 2, 6 |
| T4 | Half-finished setup bricks the install | Journal-before-mutation, reverse replay, byte-compare before every restore | 1, 4 |
| T5 | Stale DLL left installed after a patch | Byte-identical check + loud `SHAPE_CHANGED`, never silent reuse | 1, 4 |
| T6 | Handle table scan notices extra handles | One handle opened once, closed on detach; the selftest asserts the delta | 1 |
| T7 | AV/other overlays stomp `Present` | MinHook chain with re-hook on lost device, D3D11 and D3D12 paths | 5 |
| T8 | Corrupt or truncated pipe frame | Length prefix + 1 MiB cap + `PROTOCOL_VIOLATION` | 1 |
| T9 | Two hosts fight over one install | DB-backed single-session lock (setup marker) | 4 |
| T10 | Launching the player directly breaks `SteamAPI_Init` | `SteamAppId`/`SteamGameId` injected into the child environment, no install write | 1 |
| T11 | Live build is Unity, not Unreal — wrong exe launched | Profile auto-detection, exe taken from EAC `Settings.json`, bootstrap rejected | 1 |

## Residual risks

- **Undetected ≠ invisible.** A user-mode `ReadProcessMemory` loop is
  observable in principle; the design minimises frequency (fixed tick) rather
  than pretending it is invisible.
- **Patch drift is inevitable.** T3/T5 buy time and a clean failure, not
  immunity.
- **The plan's EOS proxy assumes export stability.** A major SDK bump can add
  exports; unknown exports are forwarded, not stubbed, which keeps the failure
  soft.

## Verification hooks

- `sx-cli selftest` — protocol, journal, discovery, handle delta
- Shape fixtures with the EAC directory and the SDK dll removed deliberately
- Manual: arm, boot, join a lobby, restore, diff the install tree against the
  pre-arm hash list
