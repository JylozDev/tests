namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "gravityForce", "sleepTickData"})]
public class PhysicsGravitySystem : System<ValueTuple`3<PhysicsBodyId, Vector3, VehicleSleepTickDataModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public PhysicsGravitySystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

