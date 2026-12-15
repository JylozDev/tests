namespace Models.Systems;

public class PhysicsSceneTickContactsUpdateSystem : IUpdateSystem
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly IBroadPhaseCallback _broadPhaseCallback; //Field offset: 0x18
	private readonly INarrowPhaseCallback _narrowPhaseCallback; //Field offset: 0x20

	public PhysicsSceneTickContactsUpdateSystem(PhysicsSceneModel physicsSceneModel, IBroadPhaseCallback broadPhaseCallback, INarrowPhaseCallback narrowPhaseCallback) { }

	public override void Update(ITick tick) { }

}

