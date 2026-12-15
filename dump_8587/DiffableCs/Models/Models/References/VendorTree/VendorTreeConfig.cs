namespace Models.References.VendorTree;

[BinarySerializable]
public class VendorTreeConfig
{
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <GetLockedNodesPriceItemsCountExpiringResource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <AlwaysCountedPriceItemThreshold>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsBlockedUnderRaid>k__BackingField; //Field offset: 0x1C

	public float AlwaysCountedPriceItemThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public ExpiringResourceDescription GetLockedNodesPriceItemsCountExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBlockedUnderRaid
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeConfig(ExpiringResourceDescription getLockedNodesPriceItemsCountExpiringResource, float alwaysCountedPriceItemThreshold, bool isBlockedUnderRaid) { }

	[CompilerGenerated]
	public float get_AlwaysCountedPriceItemThreshold() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_GetLockedNodesPriceItemsCountExpiringResource() { }

	[CompilerGenerated]
	public bool get_IsBlockedUnderRaid() { }

}

