namespace Mono;

[Flags]
internal enum CertificateImportFlags : int
{
	None = 0,
	DisableNativeBackend = 1,
	DisableAutomaticFallback = 2,
}

