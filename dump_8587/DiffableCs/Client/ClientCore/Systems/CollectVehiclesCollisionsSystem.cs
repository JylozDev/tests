namespace ClientCore.Systems;

public class CollectVehiclesCollisionsSystem : System<PhysicsBodyId>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private readonly IVehiclesCollisionsModel _vehiclesCollisionsModel; //Field offset: 0x48
	private readonly List<Int32> _usedContacts; //Field offset: 0x50

	public CollectVehiclesCollisionsSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IVehiclesCollisionsModel vehiclesCollisionsModel) { }

	protected virtual void Tick(ITick tick) { }

}

