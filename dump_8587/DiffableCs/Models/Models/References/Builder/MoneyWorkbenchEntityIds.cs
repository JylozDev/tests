namespace Models.References.Builder;

public class MoneyWorkbenchEntityIds : IEquatable<MoneyWorkbenchEntityIds>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, Int32> <UpgradeSpeedupSlotEntityIds>k__BackingField; //Field offset: 0x18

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

	public IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, Int32> UpgradeSpeedupSlotEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MoneyWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, Int32> UpgradeSpeedupSlotEntityIds) { }

	[CompilerGenerated]
	protected MoneyWorkbenchEntityIds(MoneyWorkbenchEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override MoneyWorkbenchEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, Int32>& UpgradeSpeedupSlotEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MoneyWorkbenchEntityIds other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, Int32> get_UpgradeSpeedupSlotEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MoneyWorkbenchEntityIds left, MoneyWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MoneyWorkbenchEntityIds left, MoneyWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_UpgradeSpeedupSlotEntityIds(IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

