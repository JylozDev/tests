namespace ClientCore.Systems;

public class CollectVehicleCollisionsWithBreakableCollidersSystem : System<PhysicsBodyId>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private readonly IVehicleCollisionsWithBreakableCollidersModel _vehicleCollisionsWithBreakableCollidersModel; //Field offset: 0x48

	public CollectVehicleCollisionsWithBreakableCollidersSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel) { }

	protected virtual void Tick(ITick tick) { }

}

