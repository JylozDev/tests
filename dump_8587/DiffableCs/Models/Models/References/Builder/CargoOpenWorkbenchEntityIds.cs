namespace Models.References.Builder;

public class CargoOpenWorkbenchEntityIds : IEquatable<CargoOpenWorkbenchEntityIds>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"SlotEntityId", "SlotInventoryEntityId"})]
	private readonly IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple`2<Int32, Int32>> <SlotsEntityId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CargoOpenWorkbenchUpgradeSlotsEntityIds <UpgradeSlotsEntityIds>k__BackingField; //Field offset: 0x20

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

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"SlotEntityId", "SlotInventoryEntityId"})]
	public IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple`2<Int32, Int32>> SlotsEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoOpenWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple`2<Int32, Int32>> SlotsEntityId, CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds) { }

	[CompilerGenerated]
	protected CargoOpenWorkbenchEntityIds(CargoOpenWorkbenchEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CargoOpenWorkbenchEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple`2<Int32, Int32>>& SlotsEntityId, out CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CargoOpenWorkbenchEntityIds other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple`2<Int32, Int32>> get_SlotsEntityId() { }

	[CompilerGenerated]
	public CargoOpenWorkbenchUpgradeSlotsEntityIds get_UpgradeSlotsEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CargoOpenWorkbenchEntityIds left, CargoOpenWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CargoOpenWorkbenchEntityIds left, CargoOpenWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_SlotsEntityId(IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple`2<Int32, Int32>> value) { }

	[CompilerGenerated]
	public void set_UpgradeSlotsEntityIds(CargoOpenWorkbenchUpgradeSlotsEntityIds value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

