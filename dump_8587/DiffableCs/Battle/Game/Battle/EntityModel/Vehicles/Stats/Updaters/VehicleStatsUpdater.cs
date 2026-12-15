namespace Game.Battle.EntityModel.Vehicles.Stats.Updaters;

public class VehicleStatsUpdater : IUpdater
{
	private readonly VehicleStatsDebugView _view; //Field offset: 0x10
	private readonly VehicleStatsModel _model; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly VehiclesClientModel _vehicles; //Field offset: 0x28
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x30
	private bool _isInsideVehicle; //Field offset: 0x38

	public VehicleStatsUpdater(VehicleStatsDebugView view, VehicleStatsModel model, IBattleEntitiesModel battleEntitiesModel, VehiclesClientModel vehicles, PhysicsSceneModel physicsSceneModel) { }

	public override void Update() { }

}

