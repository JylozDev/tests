namespace Models.Systems;

public class PhysicsDebugStartNewSubTickSystem : IUpdateSystem
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x10
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x18

	public PhysicsDebugStartNewSubTickSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	public override void Update(ITick tick) { }

}

