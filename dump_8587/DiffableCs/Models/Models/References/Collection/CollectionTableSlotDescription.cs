namespace Models.References.Collection;

[BinarySerializable]
public class CollectionTableSlotDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <RefreshCooldownTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CooldownCollectionPeriod>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CollectionDescription>> <AvailableCollectionsLazy>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<CollectionTableUpgradeSlotDescription> <RequiredUpgradeFunc>k__BackingField; //Field offset: 0x38

	public IReadOnlyList<CollectionDescription> AvailableCollections
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<CollectionDescription>> AvailableCollectionsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CooldownCollectionPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long RefreshCooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableUpgradeSlotDescription RequiredUpgrade
	{
		 get { } //Length: 37
	}

	public Func<CollectionTableUpgradeSlotDescription> RequiredUpgradeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableSlotDescription(string id, int index, Lazy<IReadOnlyList`1<CollectionDescription>> availableCollectionsLazy, int cooldownCollectionPeriod, long refreshCooldownTime, Func<CollectionTableUpgradeSlotDescription> requiredUpgradeFunc) { }

	public IReadOnlyList<CollectionDescription> get_AvailableCollections() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CollectionDescription>> get_AvailableCollectionsLazy() { }

	[CompilerGenerated]
	public int get_CooldownCollectionPeriod() { }

	[CompilerGenerated]
	public long get_RefreshCooldownTime() { }

	public CollectionTableUpgradeSlotDescription get_RequiredUpgrade() { }

	[CompilerGenerated]
	public Func<CollectionTableUpgradeSlotDescription> get_RequiredUpgradeFunc() { }

}

