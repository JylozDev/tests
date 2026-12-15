namespace Models.References.Colliders;

[BinarySerializable]
[IsReadOnly]
public struct BoxColliderDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly Vector3 <Size>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <UserType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly int <HitType>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <Restitution>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <Friction>k__BackingField; //Field offset: 0x38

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

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 18
	}

	public float Restitution
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Vector3 Size
	{
		[CompilerGenerated]
		 get { } //Length: 19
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

	public BoxColliderDescription(in Vector3 position, in Quaternion orientation, in Vector3 size, int userType, byte surfaceType, int hitType, float restitution, float friction) { }

	[CompilerGenerated]
	public float get_Friction() { }

	[CompilerGenerated]
	public int get_HitType() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public float get_Restitution() { }

	[CompilerGenerated]
	public Vector3 get_Size() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

	[CompilerGenerated]
	public int get_UserType() { }

}

