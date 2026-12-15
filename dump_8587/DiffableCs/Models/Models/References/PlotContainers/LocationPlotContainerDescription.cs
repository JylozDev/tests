namespace Models.References.PlotContainers;

public class LocationPlotContainerDescription : IEquatable<LocationPlotContainerDescription>
{
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PlotContainerEntityIds <EntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PlotContainerDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PlotContainerContextDescription <Context>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x5C

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PlotContainerContextDescription Context
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PlotContainerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PlotContainerEntityIds EntityIds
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

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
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

	public LocationPlotContainerDescription(int Index, PlotContainerEntityIds EntityIds, PlotContainerDescription Description, PlotContainerContextDescription Context, CollidersDescription Colliders, Vector3 InteractPoint, InteractDescription InteractDescription, Vector3 Position, Quaternion Orientation) { }

	[CompilerGenerated]
	protected LocationPlotContainerDescription(LocationPlotContainerDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationPlotContainerDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int Index, out PlotContainerEntityIds EntityIds, out PlotContainerDescription Description, out PlotContainerContextDescription Context, out CollidersDescription Colliders, out Vector3 InteractPoint, out InteractDescription InteractDescription, out Vector3 Position, out Quaternion Orientation) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationPlotContainerDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public PlotContainerContextDescription get_Context() { }

	[CompilerGenerated]
	public PlotContainerDescription get_Description() { }

	[CompilerGenerated]
	public PlotContainerEntityIds get_EntityIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationPlotContainerDescription left, LocationPlotContainerDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationPlotContainerDescription left, LocationPlotContainerDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Colliders(CollidersDescription value) { }

	[CompilerGenerated]
	public void set_Context(PlotContainerContextDescription value) { }

	[CompilerGenerated]
	public void set_Description(PlotContainerDescription value) { }

	[CompilerGenerated]
	public void set_EntityIds(PlotContainerEntityIds value) { }

	[CompilerGenerated]
	public void set_Index(int value) { }

	[CompilerGenerated]
	public void set_InteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_InteractPoint(Vector3 value) { }

	[CompilerGenerated]
	public void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

