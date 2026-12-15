namespace Game.Battle.Prediction;

public class BattlePredictionEntitiesUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public BattlePredictionEntitiesUpdater(IBattleEntitiesModel battleEntitiesModel, IDataModels dataModels, IDataUpdatesModel dataUpdatesModel, PredictionSimulationModel predictionSimulationModel, TimeModel time) { }

	public override void Update() { }

}

