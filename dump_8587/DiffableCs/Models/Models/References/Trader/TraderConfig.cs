namespace Models.References.Trader;

[BinarySerializable]
public class TraderConfig
{
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <GetCashItemCountExpiringResource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsBlockedUnderRaid>k__BackingField; //Field offset: 0x18

	public ExpiringResourceDescription GetCashItemCountExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBlockedUnderRaid
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TraderConfig(ExpiringResourceDescription getCashItemCountExpiringResource, bool isBlockedUnderRaid) { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_GetCashItemCountExpiringResource() { }

	[CompilerGenerated]
	public bool get_IsBlockedUnderRaid() { }

}

