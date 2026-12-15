namespace Models.Systems;

public class PhysicsSceneTickContactsSolveSystem : IUpdateSystem
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10

	public PhysicsSceneTickContactsSolveSystem(PhysicsSceneModel physicsSceneModel) { }

	public override void Update(ITick tick) { }

}

