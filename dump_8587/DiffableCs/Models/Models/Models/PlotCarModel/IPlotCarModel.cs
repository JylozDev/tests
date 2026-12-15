namespace Models.Models.PlotCarModel;

public interface IPlotCarModel : IPlotVehicleModel<PlotCarSlotDescription, CarDescription>, IPlotVehicleModel
{

	public PlotCarDestroyModel DestroyModel
	{
		 get { } //Length: 0
	}

	public PlotCarInitializeModel InitializeModel
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Boolean> IsHoodOpened
	{
		 get { } //Length: 0
	}

	public CarUpgradesSlotsModel UpgradesSlots
	{
		 get { } //Length: 0
	}

	public PlotCarDestroyModel get_DestroyModel() { }

	public PlotCarInitializeModel get_InitializeModel() { }

	public IPrimitiveModel<Boolean> get_IsHoodOpened() { }

	public CarUpgradesSlotsModel get_UpgradesSlots() { }

}

