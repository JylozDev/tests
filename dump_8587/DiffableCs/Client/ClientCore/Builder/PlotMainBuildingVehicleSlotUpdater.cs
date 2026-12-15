namespace ClientCore.Builder;

public class PlotMainBuildingVehicleSlotUpdater : IClientUpdater
{
	private readonly IMainBuildingModel _mainBuildingModel; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly List<IClientUpdater> _updater; //Field offset: 0x20
	private LocationMainBuildingDescription _description; //Field offset: 0x28

	public PlotMainBuildingVehicleSlotUpdater(IMainBuildingModel mainBuildingModel, WorldEntitiesModel worldEntitiesModel) { }

	private void Create() { }

	private void Dispose() { }

	public override void Update() { }

}

