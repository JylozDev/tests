
## D-13 - EAC service shim

The game resolves EasyAntiCheat_EOS through the SCM, so a service exists rather than a driver. It creates %ProgramData%\EasyAntiCheat with Certificates and EasyAntiCheat_EOS, a settings.json and version.txt, and HKLM\SOFTWARE\EasyAntiCheat with InstallDir. Every path, key and value is journaled before creation; uninstall replays the journal in reverse (values, keys, directories) so nothing foreign is deleted. It holds Global\EasyAntiCheat_EOS and a stop event while running. It answers no challenge - that is the attestation layer.

