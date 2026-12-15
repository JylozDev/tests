namespace Models.Systems;

public class PhysicsScenePrepareClientSystem : System<PhysicsBodyId>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public PhysicsScenePrepareClientSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

