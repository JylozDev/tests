namespace Models.Models.PlotCarInitialize;

public class PlotCarInitializeModel
{
	private readonly IPlotCarModel _model; //Field offset: 0x10

	public PlotCarInitializeModel(IPlotCarModel model) { }

	public void Initialize(WorldEntitiesModel worldEntitiesModel, LocationVehicleSlotDescription<PlotCarSlotDescription> vehicleSlotDescription) { }

}

