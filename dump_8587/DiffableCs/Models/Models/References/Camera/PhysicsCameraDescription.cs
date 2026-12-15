namespace Models.References.Camera;

[BinarySerializable]
public class PhysicsCameraDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <Width>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <Height>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <Length>k__BackingField; //Field offset: 0x28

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

	public float Width
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public PhysicsCameraDescription(string id, int index, float width, float height, float length) { }

	[CompilerGenerated]
	public float get_Height() { }

	[CompilerGenerated]
	public float get_Length() { }

	[CompilerGenerated]
	public float get_Width() { }

}

