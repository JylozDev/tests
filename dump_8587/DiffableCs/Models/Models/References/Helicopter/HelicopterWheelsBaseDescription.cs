namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterWheelsBaseDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <OffsetFromPivotY>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <OffsetFromPivotZ>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <Width>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <Length>k__BackingField; //Field offset: 0x2C

	public float Length
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float OffsetFromPivotY
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float OffsetFromPivotZ
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Width
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public HelicopterWheelsBaseDescription(string id, int index, float offsetFromPivotY, float offsetFromPivotZ, float width, float length) { }

	[CompilerGenerated]
	public float get_Length() { }

	[CompilerGenerated]
	public float get_OffsetFromPivotY() { }

	[CompilerGenerated]
	public float get_OffsetFromPivotZ() { }

	[CompilerGenerated]
	public float get_Width() { }

}

