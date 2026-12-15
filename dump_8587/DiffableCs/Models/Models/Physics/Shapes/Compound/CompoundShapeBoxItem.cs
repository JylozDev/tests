namespace Models.Physics.Shapes.Compound;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class CompoundShapeBoxItem : IEquatable<CompoundShapeBoxItem>
{
	[CompilerGenerated]
	private readonly Vector3 <LocalPosition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Quaternion <LocalOrientation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <Width>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <Height>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <Length>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <Restitution>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <Friction>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly int <HitType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x44

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public float Friction
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float Height
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public int HitType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float Length
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public Quaternion LocalOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 LocalPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public float Restitution
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public byte SurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float Width
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public CompoundShapeBoxItem(in Vector3 LocalPosition, in Quaternion LocalOrientation, float Width, float Height, float Length, float Restitution, float Friction, int HitType, byte SurfaceType) { }

	[CompilerGenerated]
	protected CompoundShapeBoxItem(CompoundShapeBoxItem original) { }

	[CompilerGenerated]
	public override CompoundShapeBoxItem <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector3 LocalPosition, out Quaternion LocalOrientation, out float Width, out float Height, out float Length, out float Restitution, out float Friction, out int HitType, out byte SurfaceType) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CompoundShapeBoxItem other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public float get_Friction() { }

	[CompilerGenerated]
	public float get_Height() { }

	[CompilerGenerated]
	public int get_HitType() { }

	[CompilerGenerated]
	public float get_Length() { }

	[CompilerGenerated]
	public Quaternion get_LocalOrientation() { }

	[CompilerGenerated]
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	public float get_Restitution() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

	[CompilerGenerated]
	public float get_Width() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CompoundShapeBoxItem left, CompoundShapeBoxItem right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CompoundShapeBoxItem left, CompoundShapeBoxItem right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Friction(float value) { }

	[CompilerGenerated]
	public void set_Height(float value) { }

	[CompilerGenerated]
	public void set_HitType(int value) { }

	[CompilerGenerated]
	public void set_Length(float value) { }

	[CompilerGenerated]
	public void set_LocalOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_LocalPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_Restitution(float value) { }

	[CompilerGenerated]
	public void set_SurfaceType(byte value) { }

	[CompilerGenerated]
	public void set_Width(float value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

