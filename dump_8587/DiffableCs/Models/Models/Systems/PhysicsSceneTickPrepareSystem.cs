namespace Models.Systems;

public class PhysicsSceneTickPrepareSystem : IUpdateSystem
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10

	public PhysicsSceneTickPrepareSystem(PhysicsSceneModel physicsSceneModel) { }

	public override void Update(ITick tick) { }

}

