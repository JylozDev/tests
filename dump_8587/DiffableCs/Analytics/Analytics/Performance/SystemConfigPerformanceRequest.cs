namespace Analytics.Performance;

public class SystemConfigPerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <Result>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <CryptoProcessor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <SecureBoot>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	private readonly bool <KernelCodeIntegrity>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private readonly bool <Iommu>k__BackingField; //Field offset: 0x43
	[CompilerGenerated]
	private readonly bool <StableOsVersion>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly bool <StrictInjectionPolicy>k__BackingField; //Field offset: 0x45
	[CompilerGenerated]
	private readonly bool <SecureFirmware>k__BackingField; //Field offset: 0x46
	[CompilerGenerated]
	private readonly bool <DmaRemapping>k__BackingField; //Field offset: 0x47
	[CompilerGenerated]
	private readonly bool <NoOutdatedOs>k__BackingField; //Field offset: 0x48

	[JsonPropertyName("crypto_processor")]
	public bool CryptoProcessor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("device_unique_identifier")]
	public string DeviceUniqueIdentifier
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("dma_remapping")]
	public bool DmaRemapping
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("iommu")]
	public bool Iommu
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("kernel_code_integrity")]
	public bool KernelCodeIntegrity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("no_outdated_os")]
	public bool NoOutdatedOs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("result")]
	public string Result
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("secure_boot")]
	public bool SecureBoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("secure_firmware")]
	public bool SecureFirmware
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("stable_os_version")]
	public bool StableOsVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("strict_injection_policy")]
	public bool StrictInjectionPolicy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SystemConfigPerformanceRequest(string result, bool cryptoProcessor, bool secureBoot, bool kernelCodeIntegrity, bool iommu, bool stableOsVersion, bool strictInjectionPolicy, bool secureFirmware, bool dmaRemapping, bool noOutdatedOs) { }

	[CompilerGenerated]
	public bool get_CryptoProcessor() { }

	public string get_DeviceUniqueIdentifier() { }

	[CompilerGenerated]
	public bool get_DmaRemapping() { }

	[CompilerGenerated]
	public bool get_Iommu() { }

	[CompilerGenerated]
	public bool get_KernelCodeIntegrity() { }

	[CompilerGenerated]
	public bool get_NoOutdatedOs() { }

	[CompilerGenerated]
	public string get_Result() { }

	[CompilerGenerated]
	public bool get_SecureBoot() { }

	[CompilerGenerated]
	public bool get_SecureFirmware() { }

	[CompilerGenerated]
	public bool get_StableOsVersion() { }

	[CompilerGenerated]
	public bool get_StrictInjectionPolicy() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

}

