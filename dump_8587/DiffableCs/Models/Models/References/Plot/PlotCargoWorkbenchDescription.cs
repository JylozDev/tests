namespace Models.References.Plot;

public class PlotCargoWorkbenchDescription
{
	[CompilerGenerated]
	private readonly PlotBuildingCargoWorkbenchSlotDescription <SlotDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoWorkbenchTypeDescription <WorkbenchType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x2C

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

	public PlotBuildingCargoWorkbenchSlotDescription SlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoWorkbenchTypeDescription WorkbenchType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotCargoWorkbenchDescription(PlotBuildingCargoWorkbenchSlotDescription slot, CargoWorkbenchTypeDescription type, Vector3 position, Quaternion orientation) { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public PlotBuildingCargoWorkbenchSlotDescription get_SlotDescription() { }

	[CompilerGenerated]
	public CargoWorkbenchTypeDescription get_WorkbenchType() { }

}

