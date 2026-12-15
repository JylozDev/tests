namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "sleep"})]
public class UpdateVehicleSleepFromPhysicsSceneSystem : System<ValueTuple`2<PhysicsBodyId, VehicleSleepModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public UpdateVehicleSleepFromPhysicsSceneSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

