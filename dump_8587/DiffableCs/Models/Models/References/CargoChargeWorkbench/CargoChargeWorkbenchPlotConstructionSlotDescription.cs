namespace Models.References.CargoChargeWorkbench;

[BinarySerializable]
public class CargoChargeWorkbenchPlotConstructionSlotDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchTypeDescription> <WorkbenchTypeFunc>k__BackingField; //Field offset: 0x30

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

	public CargoChargeWorkbenchTypeDescription WorkbenchType
	{
		 get { } //Length: 37
	}

	public Func<CargoChargeWorkbenchTypeDescription> WorkbenchTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchPlotConstructionSlotDescription(Vector3 position, Quaternion orientation, Func<CargoChargeWorkbenchTypeDescription> workbenchTypeFunc) { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public CargoChargeWorkbenchTypeDescription get_WorkbenchType() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchTypeDescription> get_WorkbenchTypeFunc() { }

}

