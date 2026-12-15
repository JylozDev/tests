namespace Models.Physics.BroadPhase.BroadPhaseCallbacks;

public class PrisonBroadPhaseCallback : IBroadPhaseCallback
{
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x10

	public PrisonBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

	public override void HandleContact(PhysicsBodyId bodyId1, int bodyType1, PhysicsBodyId bodyId2, int bodyType2, BroadPhaseContactInfo result) { }

	private static bool IsSet(int userType, int flag) { }

}

