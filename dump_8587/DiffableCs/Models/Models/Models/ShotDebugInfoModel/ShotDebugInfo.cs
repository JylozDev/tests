namespace Models.Models.ShotDebugInfoModel;

public class ShotDebugInfo : IEquatable<ShotDebugInfo>
{
	[CompilerGenerated]
	private readonly long <TickIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <LookDirection>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly ShotPartDebugInfo[] <Parts>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly HitBoxShapesData <HitBoxShapesData>k__BackingField; //Field offset: 0x38

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public HitBoxShapesData HitBoxShapesData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 LookDirection
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public ShotPartDebugInfo[] Parts
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public long TickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ShotDebugInfo(long TickIndex, Vector3 Position, Vector3 LookDirection, ShotPartDebugInfo[] Parts, HitBoxShapesData HitBoxShapesData) { }

	[CompilerGenerated]
	protected ShotDebugInfo(ShotDebugInfo original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ShotDebugInfo <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out long TickIndex, out Vector3 Position, out Vector3 LookDirection, out ShotPartDebugInfo[] Parts, out HitBoxShapesData HitBoxShapesData) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ShotDebugInfo other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public HitBoxShapesData get_HitBoxShapesData() { }

	[CompilerGenerated]
	public Vector3 get_LookDirection() { }

	[CompilerGenerated]
	public ShotPartDebugInfo[] get_Parts() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public long get_TickIndex() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ShotDebugInfo left, ShotDebugInfo right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ShotDebugInfo left, ShotDebugInfo right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_HitBoxShapesData(HitBoxShapesData value) { }

	[CompilerGenerated]
	public void set_LookDirection(Vector3 value) { }

	[CompilerGenerated]
	public void set_Parts(ShotPartDebugInfo[] value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public void set_TickIndex(long value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

