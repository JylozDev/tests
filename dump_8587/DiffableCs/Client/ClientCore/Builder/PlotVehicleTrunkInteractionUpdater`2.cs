namespace ClientCore.Builder;

public class PlotVehicleTrunkInteractionUpdater : IClientUpdater
{
	private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel; //Field offset: 0x0
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x0
	private bool _hasTrunk; //Field offset: 0x0
	private bool _hasVehicle; //Field offset: 0x0
	private TVehicleDescription _vehicle; //Field offset: 0x0

	public PlotVehicleTrunkInteractionUpdater`2(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, WorldEntitiesModel worldEntitiesModel) { }

	public override void Update() { }

}

