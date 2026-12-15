namespace Game.Battle.Prediction;

public class VehicleStartPredictionUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IBattleEntityDataModels _battleEntityDataModels; //Field offset: 0x18
	private readonly IDataModel _playerCharacterDateModel; //Field offset: 0x20
	private readonly IDataUpdatesModel _dataUpdatesModel; //Field offset: 0x28
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x30

	public VehicleStartPredictionUpdater(IBattleEntitiesModel battleEntitiesModel, IDataModels dataModels, IDataUpdatesModel dataUpdatesModel, PredictionSimulationModel predictionSimulationModel) { }

	private void AddVehicleToSimulation(int vehicleEntityId, IDataModel vehicleDataModel) { }

	private bool IsVehicleNeedStartPrediction() { }

	private void StartVehiclePrediction() { }

	public override void Update() { }

}

