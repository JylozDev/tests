namespace Game.Battle.Prediction.Updaters;

public class PartialPredictionEntitiesUpdater : IUpdater
{
	private readonly TimelineEntitiesModel _entities; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly IBattleEntityDataModels _battleEntityDataModels; //Field offset: 0x20
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x28

	public PartialPredictionEntitiesUpdater(TimelineEntitiesModel entities, WorldEntitiesModel worldEntitiesModel, IBattleEntityDataModels battleEntityDataModels, PredictionSimulationModel predictionSimulationModel) { }

	private bool CalculateNewPartialPredictionState(TimelineTimeOffsetModel timeOffset, ref TimelineEntityData entity) { }

	public override void Update() { }

}

