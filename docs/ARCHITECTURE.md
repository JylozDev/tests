# Architecture

Singularity-X makes a stock EAC-EOS build believe it booted under EAC while the
process runs driverless. Three moving parts: a launch shim, a host that owns all
state, and emulation surfaces (user-mode service stub, EOS proxy) that answer
the client with synthetic data. Features and overlay ride on the same host.

Phase 1 delivers the spine: shim → pipe → host → journal, plus shape discovery.
Later phases fill the emulation surfaces and the feature layer.

## Processes

```mermaid
flowchart LR
    Steam["Steam / steam://rungameid/4262460"] --> Shim["sx-shim.exe\n(launch interception)"]
    Shim -- "resolve + validate" --> Disc["discovery.cpp\n(ACF -> shipping exe)"]
    Shim -- "Hello + LaunchRequest" --> Host["sx-core.exe\n(host: pipe, journal, state)"]
    Host -- "CreateProcessW\n(no EAC bootstrap)" --> Game["<Game>-Win64-Shipping.exe"]
    Host --> Service["EAC service stub\n(phase 3)"]
    Host --> Journal["state.journal\n(JSONL, write-ahead)"]
    UI["ui/ (Avalonia)\nphase 4"] <-- "StatusSnapshot / Probe / LogEvent" --> Host
    Overlay["overlay/ (MinHook D3D)\ninjected UI module, phase 5"] -.-> Game
    Game -- "loads" --> Proxy["EOSSDK-Win64-Shipping.dll\n(EOS proxy, phase 2)"]
    Proxy -- "auth/lobby/session" --> Host
```

Trust boundary: only `sx-core` mutates disk or registry, and only after a
journal entry exists. The shim never touches the install.

## Launch path

```mermaid
sequenceDiagram
    participant S as Steam
    participant Sh as sx-shim
    participant D as discovery
    participant C as sx-core
    S->>Sh: steam://rungameid/4262460
    Sh->>D: DiscoverLayout(appid)
    D->>D: registry + libraryfolders.vdf -> acf -> installdir
    D-->>Sh: GameLayout + fingerprint  (or SHAPE_CHANGED)
    alt shape drift
        Sh-->>S: exit 4 with diagnostics, nothing launched
    else valid
        Sh->>C: Hello / LaunchRequest
        C->>C: journal intent
        C->>C: CreateProcessW(shipping exe, cwd=Binaries\Win64)
        C-->>Sh: LaunchResult(pid)
    end
```

## IPC

```mermaid
flowchart TB
    subgraph Wire
        F["len:u32 | sx.Frame{type, seq, reply_to, payload, error}"]
    end
    F --> R["ReadFrame (PeekNamedPipe poll + deadline)"]
    F --> W["WriteFrame (single buffer, length prefix)"]
    R --> H["handler switch"]
    H --> RSP["reply frame (always, errors included)"]
    H --> PB["ProbeBus -> Broadcast to subscribers"]
```

Semantics:

- Every request gets a reply; failures carry `error_code` + `error_text`.
- `reply_to` echoes `seq`; the client's `Call` matches on it.
- 1 MiB cap, zero-length rejected, unknown frame types answer `NOT_SUPPORTED`.
- `Subscribe` turns a connection into a stream consumer (probes, logs).

## Storage

```mermaid
flowchart LR
    Root["%LOCALAPPDATA%\SingularityX"] --> State["state/\nsettings.ini, state.journal"]
    Root --> Logs["logs/"]
    Root --> Backups["backup/<pack key>/\nfile copies, .orig bytes, registry exports"]
    Root --> Data["data/\ncached signature + offset packs"]
    Exe["<install>\data/"] -.->|read first| Packs["offsets.json, signatures.json"]
```

Data packs are looked up beside the exe first, then the machine cache, so a
portable folder works and a per-user cache still heals.

## Memory discipline

One handle, opened once, with `QUERY_LIMITED_INFORMATION | VM_READ |
VM_OPERATION | SYNCHRONIZE`. Modules come from a Toolhelp snapshot (no handle),
region sizes from `VirtualQueryEx` on the one handle. Reads are batched behind a
single call site so the count stays low and auditable.

## Failure policy

| Condition | Behaviour |
|---|---|
| Missing manifest / install | exit 3, `NOT_FOUND` |
| Two shipping exes / missing EAC dir / missing SDK | exit 4, `SHAPE_CHANGED` + notes |
| Host unreachable | shim spawns `sx-core`, retries with a deadline, then exit 5 |
| Pipe frame malformed | `PROTOCOL_VIOLATION`, connection dropped |
| Journal write fails | setup aborts before mutating |

## Phase map

1. spine (this phase): projects, IPC, discovery, journal, selftest
2. EOS proxy + auth/lobby/session payloads
3. user-mode EAC service stub and probe answering
4. UI: status, arm/restore, probe console
5. overlay: MinHook D3D11/12, ESP, hotkeys
6. signature-driven offsets, data packs, installer, docs pass
