namespace Models.References.Door;

[BinarySerializable]
public class SlideDoorPartDescription
{
	[CompilerGenerated]
	private readonly DoorPartDescription <DoorPartDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <SlideOffset>k__BackingField; //Field offset: 0x18

	public DoorPartDescription DoorPartDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 SlideOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public SlideDoorPartDescription(DoorPartDescription doorPartDescription, Vector3 slideOffset) { }

	[CompilerGenerated]
	public DoorPartDescription get_DoorPartDescription() { }

	[CompilerGenerated]
	public Vector3 get_SlideOffset() { }

}

