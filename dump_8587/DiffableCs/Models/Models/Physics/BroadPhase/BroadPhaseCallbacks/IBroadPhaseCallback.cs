namespace Models.Physics.BroadPhase.BroadPhaseCallbacks;

public interface IBroadPhaseCallback
{

	public void HandleContact(PhysicsBodyId bodyId1, int bodyType1, PhysicsBodyId bodyId2, int bodyType2, BroadPhaseContactInfo result) { }

}

