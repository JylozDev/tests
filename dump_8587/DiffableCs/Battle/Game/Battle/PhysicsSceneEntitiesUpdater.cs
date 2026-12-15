namespace Game.Battle;

public class PhysicsSceneEntitiesUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x28
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x30
	private long _lastSimulatedTickIndex; //Field offset: 0x38
	private long _lastDataTickIndex; //Field offset: 0x40

	public PhysicsSceneEntitiesUpdater(IBattleEntitiesModel battleEntitiesModel, PhysicsSceneModel physicsSceneModel, TimeModel time, PredictionSimulationModel predictionSimulationModel, IDataTickModel dataTickModel) { }

	public override void Update() { }

}

