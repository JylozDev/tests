namespace Models.References.CargoWorkbench;

[BinarySerializable]
public class CargoWorkbenchPlotConstructionSlotDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Func<CargoWorkbenchTypeDescription> <WorkbenchTypeFunc>k__BackingField; //Field offset: 0x30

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

	public CargoWorkbenchTypeDescription WorkbenchType
	{
		 get { } //Length: 37
	}

	public Func<CargoWorkbenchTypeDescription> WorkbenchTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoWorkbenchPlotConstructionSlotDescription(Vector3 position, Quaternion orientation, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc) { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public CargoWorkbenchTypeDescription get_WorkbenchType() { }

	[CompilerGenerated]
	public Func<CargoWorkbenchTypeDescription> get_WorkbenchTypeFunc() { }

}

