namespace Models.Systems;

public class PhysicsDebugCollectSubTickTransformSystem : System<Int32>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x40
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x48
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x50

	public PhysicsDebugCollectSubTickTransformSystem(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private void CollectManifoldsForBody(PhysicsBodyId bodyId, ref ManifoldPoint[] manifolds, out int manifoldsCount) { }

	protected virtual void Tick(ITick tick) { }

}

