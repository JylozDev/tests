namespace Models.Data.Settlement;

public class CollectionTableData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CollectionTableSlotDescription, CollectionTableSlotData> <>9__0_0; //Field offset: 0x8
		public static Func<CollectionTableUpgradeSlotDescription, IPrimitiveData`1<Boolean>> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal CollectionTableSlotData <.ctor>b__0_0(CollectionTableSlotDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__0_1(CollectionTableUpgradeSlotDescription description) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> <Slots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<CargoDescription> <Reward>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<CollectionTableUpgradeSlotDescription, IPrimitiveData`1<Boolean>> <UpgradeSlots>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<CargoDescription> Reward
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CollectionTableUpgradeSlotDescription, IPrimitiveData`1<Boolean>> UpgradeSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableData() { }

	[CompilerGenerated]
	public IPrimitiveData<CargoDescription> get_Reward() { }

	[CompilerGenerated]
	public ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> get_Slots() { }

	[CompilerGenerated]
	public ReferenceMapData<CollectionTableUpgradeSlotDescription, IPrimitiveData`1<Boolean>> get_UpgradeSlots() { }

}

