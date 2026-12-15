namespace ClientCore.Builder;

public class PlotVehicleSlotUpdater : IClientUpdater
{
	private readonly IClientUpdater _plotVehicleTrunkInteractionUpdater; //Field offset: 0x0

	public PlotVehicleSlotUpdater`2(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, WorldEntitiesModel worldEntitiesModel) { }

	public override void Update() { }

}

