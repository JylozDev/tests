namespace Models.References.Builder;

public class CollectionTableEntityIds : IEquatable<CollectionTableEntityIds>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <RewardEntityId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, Int32> <UpgradeSlotsEntityIds>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public int ModelEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int RewardEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, Int32> UpgradeSlotsEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CollectionTableEntityIds(int ModelEntityId, int RewardEntityId, IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, Int32> UpgradeSlotsEntityIds) { }

	[CompilerGenerated]
	protected CollectionTableEntityIds(CollectionTableEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CollectionTableEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out int RewardEntityId, out IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, Int32>& UpgradeSlotsEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CollectionTableEntityIds other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public int get_RewardEntityId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, Int32> get_UpgradeSlotsEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CollectionTableEntityIds left, CollectionTableEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CollectionTableEntityIds left, CollectionTableEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_RewardEntityId(int value) { }

	[CompilerGenerated]
	public void set_UpgradeSlotsEntityIds(IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

