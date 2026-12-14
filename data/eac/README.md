# EAC data packs

One JSON file per EAC-EOS release observed on a machine. The pack key is
`<16 hex header hash>-<file size>-<PE timestamp>` derived from
`EasyAntiCheat/EasyAntiCheat_EOS.exe`, matching `sx::BuildFingerprint::packKey()`.

Shape (filled during phase 3):

```json
{
  "$schema": "singularityx/eac/v1",
  "packKey": "0123456789abcdef-123456-1789000000",
  "service": { "name": "EasyAntiCheat_EOS", "display": "Easy Anti-Cheat", "start": 2 },
  "heartbeatMs": 15000,
  "probes": [
    { "symbol": "EAC_ServiceQuery", "expect": "running" }
  ],
  "artifacts": [
    { "path": "EasyAntiCheat_EOS.sys", "sha256": "" }
  ]
}
```

Rules:

1. A pack is only used when its `packKey` matches the live fingerprint.
2. Unknown builds fall back to signature scanning in `data/signatures.json`.
3. Every probe answer must be deterministic; no random values that the client
   could correlate across sessions.
