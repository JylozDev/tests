namespace Models.Physics.BroadPhase.BroadPhaseCallbacks;

public class HubBroadPhaseCallback : IBroadPhaseCallback
{
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x10

	public HubBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

	public override void HandleContact(PhysicsBodyId bodyId1, int bodyType1, PhysicsBodyId bodyId2, int bodyType2, BroadPhaseContactInfo result) { }

	private static bool IsSet(int userType, int flag) { }

}

