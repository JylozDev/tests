# EAC-EOS service setup

The one-minute anti-cheat kick was never an EOS or proxy problem. It was the
EAC kernel driver being absent from the system.

## Why `sc start` always returned 87
`EasyAntiCheat_EOS.exe` needs a short-lived session token in `argv[1]`, minted by
`start_protected_game.exe`. Started by SCM with no arguments it exits 87
(ERROR_INVALID_PARAMETER). Only the launcher can start it, which is why a
manually started service looks broken.

## Required state
- kernel service `EasyAntiCheat_EOSSys` -> `%ProgramData%\EasyAntiCheat_EOS\EasyAntiCheat_EOS.sys`
- service `EasyAntiCheat_EOS` -> `C:\Program Files (x86)\EasyAntiCheat_EOS\EasyAntiCheat_EOS.exe`
- game launched through `start_protected_game.exe`

`play.ps1` arms the driver and launches. The driver service is removed whenever
the user service stops, so it has to be re-armed every session.

With this in place the AC session is genuine: no `not_authorized`, no
`validation` rejections, no 403, no kick.

## Proxy status
The in-game agent validates the loaded EOSSDK module and rejects an unsigned
rebuild as "Version de fichier inconnue", after which the load fails with 126.
Matching the version resource (1.20.0.3), matching the section layout and
forwarding EOS P2P does not satisfy it. Launching stock works; the proxy is
currently a development layer only.

`deploy.ps1` installs the proxy, `deploy.ps1 -Stock` restores the stock SDK.

## Proxy runtime switches
`%LOCALAPPDATA%\SingularityX\ac.txt`, two numbers:
- first: CRC mode, 0 = crc32c, 1 = crc32, 2 = keep the server trailer
- second: reply opcode

## Observed frame format
Server challenge: `02 00 0B 00 <nonce> <12 zero bytes> <4 byte trailer>`, sent
once per second. The trailer is CRC32C-family (a genuine CRC32C table is in the
client) but no span, seed, byte order or zeroed-trailer variant reproduces it.