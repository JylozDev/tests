namespace ClientCore.Updaters;

public class UpdateVehiclesRuntimeModelsUpdater : IClientUpdater
{
	private readonly IDataModels _dataModels; //Field offset: 0x10
	private readonly IUpdatedEntitiesModel _updatedEntitiesModel; //Field offset: 0x18
	private readonly Dictionary<Int32, CarModel> _cars; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly Dictionary<Int32, Int64> _entityIdToLastDataTickIndex; //Field offset: 0x30
	private long _lastServerUpdateTs; //Field offset: 0x38

	public UpdateVehiclesRuntimeModelsUpdater(IDataModels dataModels, IUpdatedEntitiesModel updatedEntitiesModel, Dictionary<Int32, CarModel> cars, TimeModel time) { }

	private bool NeedUpdateCar(CarModel car, IDataModel carDataModel, out long newDataTickIndex) { }

	public override void Update() { }

	private void UpdateCarDriveInput(CarModel car) { }

}

