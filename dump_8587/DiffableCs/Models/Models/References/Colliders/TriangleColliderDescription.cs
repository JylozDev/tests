namespace Models.References.Colliders;

[BinarySerializable]
[IsReadOnly]
public struct TriangleColliderDescription
{
	[CompilerGenerated]
	private readonly Vector3 <PositionA>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <PositionB>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly Vector3 <PositionC>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <UserType>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <HitType>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <Restitution>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <Friction>k__BackingField; //Field offset: 0x34

	public float Friction
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int HitType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Vector3 PositionA
	{
		[CompilerGenerated]
		 get { } //Length: 18
	}

	public Vector3 PositionB
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 PositionC
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float Restitution
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public byte SurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int UserType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public TriangleColliderDescription(in Vector3 positionA, in Vector3 positionB, in Vector3 positionC, int userType, byte surfaceType, int hitType, float restitution, float friction) { }

	[CompilerGenerated]
	public float get_Friction() { }

	[CompilerGenerated]
	public int get_HitType() { }

	[CompilerGenerated]
	public Vector3 get_PositionA() { }

	[CompilerGenerated]
	public Vector3 get_PositionB() { }

	[CompilerGenerated]
	public Vector3 get_PositionC() { }

	[CompilerGenerated]
	public float get_Restitution() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

	[CompilerGenerated]
	public int get_UserType() { }

}

