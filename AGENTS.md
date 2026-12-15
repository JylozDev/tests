# Singularity-X — agent brief

Windows x64, C++20, MSVC. No CMake, no .vcxproj, no dotnet. Never add them.

## Build
- `.\build.ps1 -Target <target> -Config Release` — targets: sx-core, sx-shim, sx-cli, eos-proxy, sx-eac-service.
- Script resolves the VS instance via vswhere, enters the dev shell, drives cl.exe/lib.exe/link.exe/ml64.exe/rc.exe from a manifest.
- `windows.h` defines min/max macros: always write `std::min<uint64_t>(...)`.
- Native tools report on stderr; `$ErrorActionPreference='Continue'` keeps the pipeline alive and `$LASTEXITCODE` is authoritative.

## Runtime pieces
- `sx-shim.exe "steam://rungameid/4262460"` is the launcher. It spawns sx-core, registers `EasyAntiCheat_EOS` against `sx-eac-service.exe`, and swaps `EOSSDK-Win64-Shipping.dll` for a proxy built from `eos\proxy\proxy.cpp`.
- The proxy renames the real SDK to `EOSSDK-Win64-Shipping_orig.dll` and drops a ~104 KB stub in its place. It must carry the `VERSIONINFO` block in `eos\proxy\proxy.rc` (FileVersion 1.20.0.3, OriginalFilename EOSSDK-Win64-Shipping.dll) or EAC rejects it at launch.
- `steamapps` verify deletes the stub because it is not in the manifest. The shim must reinstall it from `build\bin\Release` on every launch — a master copy must never live only in the game folder.
- Register the service with `New-Service`, not `sc create`: `sc` rejects the argument split under PowerShell.
- With real EAC running the process is protected and nothing can read it (`Modules.Count == 0`). All memory work happens under the emulator path.

## Offsets
- `data\offsets.json` is the source of truth. `verified: true` means read directly from `dump_8587\il2cpp\dump.cs` for build 8587B1E5. Never trust a value from the public repo without checking it against the dump.
- Root chain: `Start.UnityEntry` (MonoBehaviour) +0x28 `_game` → `Game` +0xD0 → `GameModel` +0x10 `_battleModel` → `BattleModel`. Entities at `+0x90`, camera at `+0x358`.
- `BattleCharacterModel` +0x58 is the transform; `CharacterTransformModel` X/Y/Z are 4-byte floats at 0x10/0x14/0x18. `+0x38` is a pointer, not an int id.
- No static `BattleModel` exists in 8587. The repo route `battle_model_ti → +0xB8 → +0x0` is stale for this build.

## sx-find quirks (build\bin\Release\sx-find.exe)
- `table` caches the class band; it moves every launch. Never hardcode a band.
- `findname <name> <loVA> <hiVA>` needs an explicit range and matches substrings — filter for the exact name plus namespace.
- `peek <va> [len]` is VA-based and prints the address then raw hex **bytes**; rebuild integers little-endian.
- `qw`/`walk` are RVA-based. Heap VAs do not work with them.
- `scanobj <klassVA>` returns metadata entries as well as objects. Filter to rows where `+0x58` is non-null.
- PowerShell stringifies `uint64` in decimal: always format VAs with `'0x{0:X}' -f $v` before passing.
- No `--pid`; the tool picks a process itself and fails on stale ones.

## PowerShell 5.1 traps
- `0xFFFFFFFF` parses as Int32 `-1`. Mask with `4294967295`.
- `H` is an alias for `Get-History`. Do not name a function `H`.
- `Select-Object` has no `-TotalCount` (that is `Get-Content`).
- `[System.IO.File]` resolves against the process CWD — always pass absolute paths.
- Whole-file replacement via here-string is preferred over patch instructions.

## Current blocker
E-0503 SecurityViolation ~60s after entering the world, hub or raid alike. Real EAC is exonerated (vanilla runs clean past three minutes). Suspects, in order: `SxAcFromServer`/`SxAcFromPeer` return `kOk` and never answer a server challenge; `SxAcProtect` advertises `body + 64` capacity but writes `body` and reports `body`; `SxAcBuildId` returns the placeholder `0123456789abcdef0123456789abcdef`.

## Validation
`tools\sx-battle.ps1` waits for a battle, then snapshots ids and positions. Run it at spawn; the readable window is about a minute. The account is a clean alt, reached through the emulator — the main account is EOS-sanctioned and cannot spawn a world.
## Proxy log
- The proxy logs to `<module dir>\SingularityX\logs\eos-proxy.log` under the game folder, not stdout.
- `sx-shim` output in `shim_capture.txt` is launcher chatter only; it never contains proxy events.
- `sx-shim` exits after handing off to `sx-core`. `HasExited` is expected, not a failure.

## E-0503 definition of done
Session survives past five minutes in the world with `sx-find table` still returning a band.
