namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "linearVelocityModel", "angularVelocityModel"})]
public class UpdateVehicleVelocitiesFromPhysicsSceneSystem : System<ValueTuple`3<PhysicsBodyId, VelocityModel, VelocityModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly float _eps; //Field offset: 0x40

	public UpdateVehicleVelocitiesFromPhysicsSceneSystem(PhysicsSceneModel physicsSceneModel, float eps) { }

	protected virtual void Tick(ITick tick) { }

}

