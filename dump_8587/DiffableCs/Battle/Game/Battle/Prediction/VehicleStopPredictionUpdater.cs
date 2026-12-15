namespace Game.Battle.Prediction;

public class VehicleStopPredictionUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IBattleEntityDataModels _battleEntityDataModels; //Field offset: 0x18
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x20

	public VehicleStopPredictionUpdater(IBattleEntitiesModel battleEntitiesModel, IBattleEntityDataModels battleEntityDataModels, PredictionSimulationModel predictionSimulationModel) { }

	private bool IsVehicleNeedStopPrediction() { }

	private void StopVehiclePrediction() { }

	public override void Update() { }

}

