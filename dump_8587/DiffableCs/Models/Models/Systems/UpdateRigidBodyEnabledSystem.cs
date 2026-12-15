namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "rigidBodyEnabledModel"})]
public class UpdateRigidBodyEnabledSystem : System<ValueTuple`2<PhysicsBodyId, IRigidBodyEnabledModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public UpdateRigidBodyEnabledSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

