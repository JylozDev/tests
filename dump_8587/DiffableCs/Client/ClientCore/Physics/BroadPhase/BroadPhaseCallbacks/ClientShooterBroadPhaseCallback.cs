namespace ClientCore.Physics.BroadPhase.BroadPhaseCallbacks;

public class ClientShooterBroadPhaseCallback : IBroadPhaseCallback
{
	private readonly IBroadPhaseCallback _baseCallback; //Field offset: 0x10
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x18
	private readonly IPredictionWorldEntitiesModel _predictionWorldEntitiesModel; //Field offset: 0x20

	public ClientShooterBroadPhaseCallback(IBroadPhaseCallback baseCallback, PhysicsBodiesModel physicsBodiesModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel) { }

	public override void HandleContact(PhysicsBodyId bodyId1, int bodyType1, PhysicsBodyId bodyId2, int bodyType2, BroadPhaseContactInfo result) { }

}

