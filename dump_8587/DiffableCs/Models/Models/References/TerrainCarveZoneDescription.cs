namespace Models.References;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class TerrainCarveZoneDescription : IEquatable<TerrainCarveZoneDescription>
{
	[CompilerGenerated]
	private readonly Vector2 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector2 <BasisX>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector2 <BasisZ>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector2 <Size>k__BackingField; //Field offset: 0x28

	public Vector2 BasisX
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Vector2 BasisZ
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public Vector2 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Vector2 Size
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TerrainCarveZoneDescription(Vector2 Position, Vector2 BasisX, Vector2 BasisZ, Vector2 Size) { }

	[CompilerGenerated]
	protected TerrainCarveZoneDescription(TerrainCarveZoneDescription original) { }

	[CompilerGenerated]
	public override TerrainCarveZoneDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector2 Position, out Vector2 BasisX, out Vector2 BasisZ, out Vector2 Size) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TerrainCarveZoneDescription other) { }

	[CompilerGenerated]
	public Vector2 get_BasisX() { }

	[CompilerGenerated]
	public Vector2 get_BasisZ() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public Vector2 get_Position() { }

	[CompilerGenerated]
	public Vector2 get_Size() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TerrainCarveZoneDescription left, TerrainCarveZoneDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TerrainCarveZoneDescription left, TerrainCarveZoneDescription right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_BasisX(Vector2 value) { }

	[CompilerGenerated]
	public void set_BasisZ(Vector2 value) { }

	[CompilerGenerated]
	public void set_Position(Vector2 value) { }

	[CompilerGenerated]
	public void set_Size(Vector2 value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

