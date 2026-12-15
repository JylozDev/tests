namespace Models.References.Door;

[BinarySerializable]
public class DoorColliderDescription
{
	[CompilerGenerated]
	private readonly int <UserType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <Width>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <Height>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <Length>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Vector3 <LocalPosition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Quaternion <LocalRotation>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly byte <SurfaceType>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly int <HitType>k__BackingField; //Field offset: 0x40

	public float Height
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int HitType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float Length
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Vector3 LocalPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Quaternion LocalRotation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public byte SurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int UserType
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public float Width
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public DoorColliderDescription(int userType, float width, float height, float length, Vector3 localPosition, Quaternion localRotation, byte surfaceType, int hitType) { }

	[CompilerGenerated]
	public float get_Height() { }

	[CompilerGenerated]
	public int get_HitType() { }

	[CompilerGenerated]
	public float get_Length() { }

	[CompilerGenerated]
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	public Quaternion get_LocalRotation() { }

	[CompilerGenerated]
	public byte get_SurfaceType() { }

	[CompilerGenerated]
	public int get_UserType() { }

	[CompilerGenerated]
	public float get_Width() { }

}

