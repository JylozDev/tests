namespace Epic.OnlineServices.AntiCheatCommon;

[Flags]
public enum AntiCheatCommonClientSystemConfig : int
{
	None = 0,
	CryptoProcessor = 1,
	SecureBoot = 2,
	KernelCodeIntegrity = 4,
	Iommu = 8,
	StableOSVersion = 16,
	StrictInjectionPolicy = 32,
	SecureFirmware = 64,
	DmaRemapping = 128,
	NoOutdatedOS = 256,
}

