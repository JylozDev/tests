namespace Game.Battle.Prediction.Updaters;

public class PhysicsPredictionEntitiesUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x20
	private readonly TimelineEntitiesModel _entities; //Field offset: 0x28
	private readonly TimelineExtrapolateAroundEntityModel _extrapolateAroundEntity; //Field offset: 0x30
	private readonly TimeModel _time; //Field offset: 0x38

	public PhysicsPredictionEntitiesUpdater(IBattleEntitiesModel battleEntitiesModel, PredictionSimulationModel predictionSimulationModel, TimelineEntitiesModel entities, TimelineExtrapolateAroundEntityModel extrapolateAroundEntity, TimeModel time) { }

	public override void Update() { }

	private void UpdateWithExtrapolateAround() { }

	private void UpdateWithoutExtrapolateAround() { }

}

