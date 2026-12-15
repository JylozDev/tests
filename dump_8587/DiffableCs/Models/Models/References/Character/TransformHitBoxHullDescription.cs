namespace Models.References.Character;

[BinarySerializable]
public class TransformHitBoxHullDescription
{
	[CompilerGenerated]
	private readonly int <HitType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly PhysicsHullShapesDescription <HullDef>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <LocalPosition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Quaternion <LocalOrientation>k__BackingField; //Field offset: 0x2C

	public int HitType
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public PhysicsHullShapesDescription HullDef
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Quaternion LocalOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 LocalPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public byte SurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TransformHitBoxHullDescription(int hitType, byte surfaceType, PhysicsHullShapesDescription hullDef, in Vector3 localPosition, in Quaternion localOrientation) { }

	[CompilerGenerated]
	public int get_HitType() { }

	[CompilerGenerated]
	public PhysicsHullShapesDescription get_HullDef() { }

	[CompilerGenerated]
	public Quaternion get_LocalOrientation() { }

	[CompilerGenerated]
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

}

