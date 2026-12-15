namespace Models.Models.CargoChargeWorkbenches;

public class CargoChargeWorkbenchesModel
{
	private readonly Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> _models; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> <Models>k__BackingField; //Field offset: 0x18

	public Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> Models
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchesModel() { }

	public void Add(PlotBuildingCargoChargeWorkbenchSlotDescription slot, CargoChargeWorkbenchModel model) { }

	[CompilerGenerated]
	public Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> get_Models() { }

	public void Remove(PlotBuildingCargoChargeWorkbenchSlotDescription slot) { }

}

