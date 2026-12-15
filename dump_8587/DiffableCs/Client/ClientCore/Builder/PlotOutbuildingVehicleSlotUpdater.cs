namespace ClientCore.Builder;

public class PlotOutbuildingVehicleSlotUpdater : IClientUpdater
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly List<IClientUpdater> _updater; //Field offset: 0x18
	private LocationOutbuildingDescription _description; //Field offset: 0x20
	private readonly OutbuildingModel _outbuildingModel; //Field offset: 0x28

	public PlotOutbuildingVehicleSlotUpdater(OutbuildingModel outbuildingModel, WorldEntitiesModel worldEntitiesModel) { }

	private void Create() { }

	private void Dispose() { }

	public override void Update() { }

}

