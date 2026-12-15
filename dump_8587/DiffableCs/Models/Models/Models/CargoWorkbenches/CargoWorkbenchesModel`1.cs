namespace Models.Models.CargoWorkbenches;

public class CargoWorkbenchesModel
{
	private readonly Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> _models; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> <Models>k__BackingField; //Field offset: 0x0

	public Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> Models
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoWorkbenchesModel`1() { }

	public void Add(PlotBuildingCargoWorkbenchSlotDescription slot, T model) { }

	[CompilerGenerated]
	public Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> get_Models() { }

	public void Remove(PlotBuildingCargoWorkbenchSlotDescription slot) { }

}

