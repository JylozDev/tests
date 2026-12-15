namespace Models.References.Builder;

public class CargoExchangeWorkbenchEntityIds : IEquatable<CargoExchangeWorkbenchEntityIds>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, Int32> <SlotEntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, Int32> <SpeedupUpgradeSlotEntityIds>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> <AdditionalSlotUpgradeSlotEntityIds>k__BackingField; //Field offset: 0x28

	public IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> AdditionalSlotUpgradeSlotEntityIds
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

	public IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, Int32> SlotEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, Int32> SpeedupUpgradeSlotEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoExchangeWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, Int32> SlotEntityIds, IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, Int32> SpeedupUpgradeSlotEntityIds, IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> AdditionalSlotUpgradeSlotEntityIds) { }

	[CompilerGenerated]
	protected CargoExchangeWorkbenchEntityIds(CargoExchangeWorkbenchEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CargoExchangeWorkbenchEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, Int32>& SlotEntityIds, out IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, Int32>& SpeedupUpgradeSlotEntityIds, out IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, Int32>& AdditionalSlotUpgradeSlotEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CargoExchangeWorkbenchEntityIds other) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> get_AdditionalSlotUpgradeSlotEntityIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, Int32> get_SlotEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, Int32> get_SpeedupUpgradeSlotEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CargoExchangeWorkbenchEntityIds left, CargoExchangeWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CargoExchangeWorkbenchEntityIds left, CargoExchangeWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_AdditionalSlotUpgradeSlotEntityIds(IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_SlotEntityIds(IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_SpeedupUpgradeSlotEntityIds(IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

