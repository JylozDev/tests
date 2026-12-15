namespace Models.References.Builder;

public class GarageEntityIds : IEquatable<GarageEntityIds`1<TPlotVehicleSlotDescription>>
{
	[CompilerGenerated]
	private readonly int <GarageId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<TPlotVehicleSlotDescription, Int32> <SlotIds>k__BackingField; //Field offset: 0x0

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 57
	}

	public int GarageId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IReadOnlyDictionary<TPlotVehicleSlotDescription, Int32> SlotIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public GarageEntityIds`1(int GarageId, IReadOnlyDictionary<TPlotVehicleSlotDescription, Int32> SlotIds) { }

	[CompilerGenerated]
	protected GarageEntityIds`1(GarageEntityIds<TPlotVehicleSlotDescription> original) { }

	[CompilerGenerated]
	public override GarageEntityIds<TPlotVehicleSlotDescription> <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int GarageId, out IReadOnlyDictionary<TPlotVehicleSlotDescription, Int32>& SlotIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override bool Equals(GarageEntityIds<TPlotVehicleSlotDescription> other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_GarageId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<TPlotVehicleSlotDescription, Int32> get_SlotIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(GarageEntityIds<TPlotVehicleSlotDescription> left, GarageEntityIds<TPlotVehicleSlotDescription> right) { }

	[CompilerGenerated]
	public static bool op_Inequality(GarageEntityIds<TPlotVehicleSlotDescription> left, GarageEntityIds<TPlotVehicleSlotDescription> right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_GarageId(int value) { }

	[CompilerGenerated]
	public void set_SlotIds(IReadOnlyDictionary<TPlotVehicleSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

