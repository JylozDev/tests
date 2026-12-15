namespace DevToDev.Core.Internal.Domain.Entities;

internal sealed class PackageEntity
{
	[CompilerGenerated]
	private readonly string <Language>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ApplicationVersion>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ApplicationBuildVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <SdkVersion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <SdkCodeVersion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <Bundle>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <PlatformKey>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <Engine>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly JObject[] <EventJsons>k__BackingField; //Field offset: 0x50
	public readonly string Uuid; //Field offset: 0x58

	public string ApplicationBuildVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ApplicationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Bundle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Engine
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JObject[] EventJsons
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Language
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string PlatformKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SdkCodeVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string SdkVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PackageEntity(string language, string applicationVersion, string applicationBuildVersion, string sdkVersion, long sdkCodeVersion, string bundle, string platformKey, string engine, JObject[] eventJsons) { }

	[CompilerGenerated]
	public string get_ApplicationBuildVersion() { }

	[CompilerGenerated]
	public string get_ApplicationVersion() { }

	[CompilerGenerated]
	public string get_Bundle() { }

	[CompilerGenerated]
	public string get_Engine() { }

	[CompilerGenerated]
	public JObject[] get_EventJsons() { }

	[CompilerGenerated]
	public string get_Language() { }

	[CompilerGenerated]
	public string get_PlatformKey() { }

	[CompilerGenerated]
	public long get_SdkCodeVersion() { }

	[CompilerGenerated]
	public string get_SdkVersion() { }

	public JObject ToJson() { }

	public Package ToPackage() { }

}

