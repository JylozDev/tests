namespace Models.References.Plot;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class PlotGarageSlotDescription : IEquatable<PlotGarageSlotDescription>
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <InitialDirtyLevel>k__BackingField; //Field offset: 0x2C

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public float InitialDirtyLevel
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public PlotGarageSlotDescription(Vector3 Position, Quaternion Orientation, float InitialDirtyLevel) { }

	[CompilerGenerated]
	protected PlotGarageSlotDescription(PlotGarageSlotDescription original) { }

	[CompilerGenerated]
	public override PlotGarageSlotDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector3 Position, out Quaternion Orientation, out float InitialDirtyLevel) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(PlotGarageSlotDescription other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public float get_InitialDirtyLevel() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(PlotGarageSlotDescription left, PlotGarageSlotDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(PlotGarageSlotDescription left, PlotGarageSlotDescription right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_InitialDirtyLevel(float value) { }

	[CompilerGenerated]
	public void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

