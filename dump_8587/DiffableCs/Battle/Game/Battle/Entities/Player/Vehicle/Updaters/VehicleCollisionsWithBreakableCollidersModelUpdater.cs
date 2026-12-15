namespace Game.Battle.Entities.Player.Vehicle.Updaters;

public class VehicleCollisionsWithBreakableCollidersModelUpdater : IUpdater
{
	private const long _ignoreOnCollisionTime = 500; //Field offset: 0x0
	private readonly IVehicleCollisionsWithBreakableCollidersModel _vehicleCollisionsWithBreakableCollidersModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"endTs", "bodyId"})]
	private readonly Queue<ValueTuple`2<Int64, PhysicsBodyId>> _currentCollisions; //Field offset: 0x30
	private bool _isInVehicle; //Field offset: 0x38

	public VehicleCollisionsWithBreakableCollidersModelUpdater(IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, IBattleEntitiesModel battleEntitiesModel, InVehicleModel inVehicleModel, INow now, IRegisterDisposable registerDisposable) { }

	private void AddNewCollisions() { }

	private void Dispose() { }

	private void RemoveOldCollisions() { }

	private bool TryGetBreakableColliderSetEntityModel(PhysicsBodyId breakableColliderBodyId, out BreakableColliderSetEntityModel result) { }

	public override void Update() { }

}

