namespace Models.Models.TickDataModels.Vehicle;

public class VehicleTickDataModel : IEquatable<VehicleTickDataModel>
{
	[CompilerGenerated]
	private readonly VehicleTransformTickDataModel <TransformTickData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehicleLinksTickDataModel <LinksTickData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly VehicleSleepTickDataModel <SleepTickData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly VehicleWaterTickDataModel <WaterTickData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly VehicleEngineTickDataModel <EngineTickData>k__BackingField; //Field offset: 0x30

	public VehicleEngineTickDataModel EngineTickData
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

	public VehicleLinksTickDataModel LinksTickData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public VehicleSleepTickDataModel SleepTickData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public VehicleTransformTickDataModel TransformTickData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public VehicleWaterTickDataModel WaterTickData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public VehicleTickDataModel(VehicleTransformTickDataModel TransformTickData, VehicleLinksTickDataModel LinksTickData, VehicleSleepTickDataModel SleepTickData, VehicleWaterTickDataModel WaterTickData, VehicleEngineTickDataModel EngineTickData) { }

	[CompilerGenerated]
	protected VehicleTickDataModel(VehicleTickDataModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override VehicleTickDataModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out VehicleTransformTickDataModel TransformTickData, out VehicleLinksTickDataModel LinksTickData, out VehicleSleepTickDataModel SleepTickData, out VehicleWaterTickDataModel WaterTickData, out VehicleEngineTickDataModel EngineTickData) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(VehicleTickDataModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public VehicleEngineTickDataModel get_EngineTickData() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public VehicleLinksTickDataModel get_LinksTickData() { }

	[CompilerGenerated]
	public VehicleSleepTickDataModel get_SleepTickData() { }

	[CompilerGenerated]
	public VehicleTransformTickDataModel get_TransformTickData() { }

	[CompilerGenerated]
	public VehicleWaterTickDataModel get_WaterTickData() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(VehicleTickDataModel left, VehicleTickDataModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(VehicleTickDataModel left, VehicleTickDataModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_EngineTickData(VehicleEngineTickDataModel value) { }

	[CompilerGenerated]
	public void set_LinksTickData(VehicleLinksTickDataModel value) { }

	[CompilerGenerated]
	public void set_SleepTickData(VehicleSleepTickDataModel value) { }

	[CompilerGenerated]
	public void set_TransformTickData(VehicleTransformTickDataModel value) { }

	[CompilerGenerated]
	public void set_WaterTickData(VehicleWaterTickDataModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

