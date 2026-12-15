namespace Models.Physics.BroadPhase.BroadPhaseCallbacks;

public class DefaultBroadPhaseCallback : IBroadPhaseCallback
{

	public DefaultBroadPhaseCallback() { }

	public override void HandleContact(PhysicsBodyId bodyId1, int bodyType1, PhysicsBodyId bodyId2, int bodyType2, BroadPhaseContactInfo result) { }

}

