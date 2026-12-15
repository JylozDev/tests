namespace Models.References.Builder;

public class CargoOpenWorkbenchUpgradeSlotsEntityIds : IEquatable<CargoOpenWorkbenchUpgradeSlotsEntityIds>
{
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> <AdditionalSlotsEntityIds>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, Int32> <SpeedupSlotsEntityIds>k__BackingField; //Field offset: 0x18

	public IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> AdditionalSlotsEntityIds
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

	public IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, Int32> SpeedupSlotsEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoOpenWorkbenchUpgradeSlotsEntityIds(IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> AdditionalSlotsEntityIds, IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, Int32> SpeedupSlotsEntityIds) { }

	[CompilerGenerated]
	protected CargoOpenWorkbenchUpgradeSlotsEntityIds(CargoOpenWorkbenchUpgradeSlotsEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CargoOpenWorkbenchUpgradeSlotsEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, Int32>& AdditionalSlotsEntityIds, out IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, Int32>& SpeedupSlotsEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CargoOpenWorkbenchUpgradeSlotsEntityIds other) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> get_AdditionalSlotsEntityIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, Int32> get_SpeedupSlotsEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CargoOpenWorkbenchUpgradeSlotsEntityIds left, CargoOpenWorkbenchUpgradeSlotsEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CargoOpenWorkbenchUpgradeSlotsEntityIds left, CargoOpenWorkbenchUpgradeSlotsEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_AdditionalSlotsEntityIds(IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_SpeedupSlotsEntityIds(IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

