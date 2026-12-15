namespace Models.References.Builder;

public class CargoProductionWorkbenchEntityIds : IEquatable<CargoProductionWorkbenchEntityIds>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchUpgradesEntityIds <UpgradesEntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, Int32> <ResultCargoSlotsEntityIds>k__BackingField; //Field offset: 0x20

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

	public IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, Int32> ResultCargoSlotsEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoProductionWorkbenchEntityIds(int ModelEntityId, CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds, IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, Int32> ResultCargoSlotsEntityIds) { }

	[CompilerGenerated]
	protected CargoProductionWorkbenchEntityIds(CargoProductionWorkbenchEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CargoProductionWorkbenchEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds, out IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, Int32>& ResultCargoSlotsEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CargoProductionWorkbenchEntityIds other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, Int32> get_ResultCargoSlotsEntityIds() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchUpgradesEntityIds get_UpgradesEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CargoProductionWorkbenchEntityIds left, CargoProductionWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CargoProductionWorkbenchEntityIds left, CargoProductionWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_ResultCargoSlotsEntityIds(IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_UpgradesEntityIds(CargoProductionWorkbenchUpgradesEntityIds value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

