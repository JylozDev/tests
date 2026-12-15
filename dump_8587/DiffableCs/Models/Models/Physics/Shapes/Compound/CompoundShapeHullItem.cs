namespace Models.Physics.Shapes.Compound;

[BinarySerializable]
public class CompoundShapeHullItem : IEquatable<CompoundShapeHullItem>
{
	[CompilerGenerated]
	private readonly Vector3 <LocalPosition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Quaternion <LocalOrientation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly PhysicsHullShapesDescription <HullDef>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <Restitution>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <Friction>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly int <HitType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x44

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public float Friction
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

	public PhysicsHullShapesDescription HullDef
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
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

	public CompoundShapeHullItem(in Vector3 LocalPosition, in Quaternion LocalOrientation, PhysicsHullShapesDescription HullDef, float Restitution, float Friction, int HitType, byte SurfaceType) { }

	[CompilerGenerated]
	protected CompoundShapeHullItem(CompoundShapeHullItem original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CompoundShapeHullItem <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector3 LocalPosition, out Quaternion LocalOrientation, out PhysicsHullShapesDescription HullDef, out float Restitution, out float Friction, out int HitType, out byte SurfaceType) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CompoundShapeHullItem other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public float get_Friction() { }

	[CompilerGenerated]
	public int get_HitType() { }

	[CompilerGenerated]
	public PhysicsHullShapesDescription get_HullDef() { }

	[CompilerGenerated]
	public Quaternion get_LocalOrientation() { }

	[CompilerGenerated]
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	public float get_Restitution() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CompoundShapeHullItem left, CompoundShapeHullItem right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CompoundShapeHullItem left, CompoundShapeHullItem right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Friction(float value) { }

	[CompilerGenerated]
	public void set_HitType(int value) { }

	[CompilerGenerated]
	public void set_HullDef(PhysicsHullShapesDescription value) { }

	[CompilerGenerated]
	public void set_LocalOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_LocalPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_Restitution(float value) { }

	[CompilerGenerated]
	public void set_SurfaceType(byte value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

