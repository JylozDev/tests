namespace Models.References.Collection;

[BinarySerializable]
public class CollectionConfig
{
	[CompilerGenerated]
	private readonly int <MaxCooldownCollectionPeriod>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxItemCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Func<CollectionTableUpgradeSlotDescription> <LegendaryUpgradeSlotFunc>k__BackingField; //Field offset: 0x18

	public CollectionTableUpgradeSlotDescription LegendaryUpgradeSlot
	{
		 get { } //Length: 37
	}

	public Func<CollectionTableUpgradeSlotDescription> LegendaryUpgradeSlotFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxCooldownCollectionPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxItemCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CollectionConfig(int maxCooldownCollectionPeriod, int maxItemCount, Func<CollectionTableUpgradeSlotDescription> legendaryUpgradeSlotFunc) { }

	public CollectionTableUpgradeSlotDescription get_LegendaryUpgradeSlot() { }

	[CompilerGenerated]
	public Func<CollectionTableUpgradeSlotDescription> get_LegendaryUpgradeSlotFunc() { }

	[CompilerGenerated]
	public int get_MaxCooldownCollectionPeriod() { }

	[CompilerGenerated]
	public int get_MaxItemCount() { }

}

