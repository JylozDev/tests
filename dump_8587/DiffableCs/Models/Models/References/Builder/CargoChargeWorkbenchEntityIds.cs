namespace Models.References.Builder;

public class CargoChargeWorkbenchEntityIds : IEquatable<CargoChargeWorkbenchEntityIds>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoInventorySlotDescription, Int32> <CargoInventorySlotEntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CargoChargeWorkbenchUpgradesEntityIds <UpgradesEntityIds>k__BackingField; //Field offset: 0x20

	public IReadOnlyDictionary<CargoInventorySlotDescription, Int32> CargoInventorySlotEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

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

	public CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoChargeWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoInventorySlotDescription, Int32> CargoInventorySlotEntityIds, CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds) { }

	[CompilerGenerated]
	protected CargoChargeWorkbenchEntityIds(CargoChargeWorkbenchEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CargoChargeWorkbenchEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoInventorySlotDescription, Int32>& CargoInventorySlotEntityIds, out CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CargoChargeWorkbenchEntityIds other) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoInventorySlotDescription, Int32> get_CargoInventorySlotEntityIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public CargoChargeWorkbenchUpgradesEntityIds get_UpgradesEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CargoChargeWorkbenchEntityIds left, CargoChargeWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CargoChargeWorkbenchEntityIds left, CargoChargeWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CargoInventorySlotEntityIds(IReadOnlyDictionary<CargoInventorySlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_UpgradesEntityIds(CargoChargeWorkbenchUpgradesEntityIds value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

