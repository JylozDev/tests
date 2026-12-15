namespace Models.References.Plot;

[BinarySerializable]
public class PlotDoorDescription
{
	[CompilerGenerated]
	private readonly Func<DoorDescription> <DoorDescriptionFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly DoorOpenDirection <OpenDirection>k__BackingField; //Field offset: 0x34

	public DoorDescription DoorDescription
	{
		 get { } //Length: 37
	}

	public Func<DoorDescription> DoorDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorOpenDirection OpenDirection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public PlotDoorDescription(Func<DoorDescription> doorDescriptionFunc, Vector3 position, Quaternion orientation, DoorOpenDirection openDirection) { }

	public DoorDescription get_DoorDescription() { }

	[CompilerGenerated]
	public Func<DoorDescription> get_DoorDescriptionFunc() { }

	[CompilerGenerated]
	public DoorOpenDirection get_OpenDirection() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

}

