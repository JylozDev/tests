namespace Models.Systems;

public class PhysicsSceneClearContactEventsSystem : IUpdateSystem
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10

	public PhysicsSceneClearContactEventsSystem(PhysicsSceneModel physicsSceneModel) { }

	public override void Update(ITick tick) { }

}

