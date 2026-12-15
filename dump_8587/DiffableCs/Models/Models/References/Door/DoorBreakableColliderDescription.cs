namespace Models.References.Door;

[BinarySerializable]
public class DoorBreakableColliderDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <UserType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <Width>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <Height>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <Length>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Vector3 <LocalPosition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <LocalRotation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Func<BreakableColliderDescription> <BreakableColliderFunc>k__BackingField; //Field offset: 0x50

	public BreakableColliderDescription BreakableCollider
	{
		 get { } //Length: 37
	}

	public Func<BreakableColliderDescription> BreakableColliderFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float Height
	{
		[CompilerGenerated]
		 get { } //Length: 6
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

	public int UserType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float Width
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public DoorBreakableColliderDescription(string id, int index, int userType, float width, float height, float length, Vector3 localPosition, Quaternion localRotation, Func<BreakableColliderDescription> breakableColliderFunc) { }

	public BreakableColliderDescription get_BreakableCollider() { }

	[CompilerGenerated]
	public Func<BreakableColliderDescription> get_BreakableColliderFunc() { }

	[CompilerGenerated]
	public float get_Height() { }

	[CompilerGenerated]
	public float get_Length() { }

	[CompilerGenerated]
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	public Quaternion get_LocalRotation() { }

	[CompilerGenerated]
	public int get_UserType() { }

	[CompilerGenerated]
	public float get_Width() { }

}

