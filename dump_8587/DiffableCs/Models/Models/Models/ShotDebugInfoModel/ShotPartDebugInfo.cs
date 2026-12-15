namespace Models.Models.ShotDebugInfoModel;

public class ShotPartDebugInfo : IEquatable<ShotPartDebugInfo>
{
	[CompilerGenerated]
	private readonly Vector3 <From>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <To>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Vector3[] <Hits>k__BackingField; //Field offset: 0x28

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public Vector3 From
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Vector3[] Hits
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 To
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public ShotPartDebugInfo(Vector3 From, Vector3 To, Vector3[] Hits) { }

	[CompilerGenerated]
	protected ShotPartDebugInfo(ShotPartDebugInfo original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ShotPartDebugInfo <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector3 From, out Vector3 To, out Vector3[] Hits) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ShotPartDebugInfo other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public Vector3 get_From() { }

	[CompilerGenerated]
	public Vector3[] get_Hits() { }

	[CompilerGenerated]
	public Vector3 get_To() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ShotPartDebugInfo left, ShotPartDebugInfo right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ShotPartDebugInfo left, ShotPartDebugInfo right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_From(Vector3 value) { }

	[CompilerGenerated]
	public void set_Hits(Vector3[] value) { }

	[CompilerGenerated]
	public void set_To(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

