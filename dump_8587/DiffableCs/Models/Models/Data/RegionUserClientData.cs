namespace Models.Data;

public class RegionUserClientData : CompositeData
{
	[CompilerGenerated]
	private readonly RegionUserCommonPartData <CommonPart>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly RegionUserClientPartData <ClientPart>k__BackingField; //Field offset: 0x28

	public RegionUserClientPartData ClientPart
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserCommonPartData CommonPart
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserClientData() { }

	public RegionUserClientData(RegionUserCommonPartData commonPart, RegionUserClientPartData clientPart) { }

	[CompilerGenerated]
	public RegionUserClientPartData get_ClientPart() { }

	[CompilerGenerated]
	public RegionUserCommonPartData get_CommonPart() { }

}

