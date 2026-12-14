# Singularity-X

Driverless, out-of-process EAC-EOS emulation for **ROB RUN** (UE, x64), with a
one-click arm/restore and a live D3D overlay.

Phase 1 (this tree) is the control spine: launch interception, Steam manifest
discovery with loud shape validation, a length-prefixed protobuf pipe, a
write-ahead journal and a selftest that proves all of it.

## Build

```powershell
.\build.ps1                        # Release, all targets
.\build.ps1 -Config Debug          # debug symbols
.\build.ps1 -Target sx-cli         # single target
.\build.ps1 -Clean                 # wipe build/
```

Requires VS 2022 with the Desktop C++ workload (MSVC x64). No CMake, no protoc.
Binaries land in `build\bin\<Config>\`.

## Verify

```powershell
.\build\bin\Debug\sx-cli.exe selftest
```

Covers SHA-256 vectors, wire/frame roundtrips and rejects, pipe handshake,
error replies, journal replay/compaction, discovery against a synthetic Steam
tree (including deliberate shape breaks), single-handle discipline, settings
persistence, build fingerprinting and the probe bus. Exit code 0 means green.

## Use

```powershell
# what would be launched, no side effects
.\build\bin\Debug\sx-shim.exe --resolve --json

# resolve + start the game through the host
.\build\bin\Debug\sx-shim.exe

# host status / shutdown
.\build\bin\Debug\sx-cli.exe status --sandbox live
.\build\bin\Debug\sx-cli.exe shutdown --sandbox live
```

`sx-shim` accepts a `steam://rungameid/4262460` URL as its first argument, so it
can be registered as the handler for the game's Steam launch.

## Layout

| Path | Contents |
|---|---|
| `core/` | logging, settings, journal, discovery, wire/messages, pipe, probe bus |
| `mem/` | single-handle process access, Toolhelp module enumeration |
| `shims/sx-shim/` | launch interception entry point |
| `tools/sx-core/` | host (pipe server, handler, journal owner) |
| `tools/sx-cli/` | selftest + status/shutdown harness |
| `proto/` | `sx.proto` reference schema |
| `docs/` | architecture, decisions, threat model |
| `eos/`, `eac/`, `features/`, `overlay/`, `ui/` | phases 2-5 |
| `data/`, `installer/` | packs and packaging |

## Exit codes (sx-shim)

`0` ok · `2` usage · `3` not found · `4` shape changed · `5` transport · `6` launch

See `docs/ARCHITECTURE.md`, `docs/DECISIONS.md` and `docs/THREAT-MODEL.md`.
