namespace Models.References.Door;

[BinarySerializable]
public class SwingDoorPartDescription
{
	[CompilerGenerated]
	private readonly DoorPartDescription <DoorPartDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <OpeningAngleDegrees>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Quaternion <OpeningForwardRotation>k__BackingField; //Field offset: 0x1C

	public DoorPartDescription DoorPartDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float OpeningAngleDegrees
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Quaternion OpeningForwardRotation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public SwingDoorPartDescription(DoorPartDescription doorPartDescription, float openingAngleDegrees) { }

	[CompilerGenerated]
	public DoorPartDescription get_DoorPartDescription() { }

	[CompilerGenerated]
	public float get_OpeningAngleDegrees() { }

	[CompilerGenerated]
	public Quaternion get_OpeningForwardRotation() { }

}

