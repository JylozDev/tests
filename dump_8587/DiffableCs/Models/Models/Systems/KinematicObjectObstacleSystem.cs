namespace Models.Systems;

public class KinematicObjectObstacleSystem : IUpdateSystem
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> _kinematicVsCharacterSpecialCollisions; //Field offset: 0x18
	private readonly PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> _kinematicVsVehicleSpecialCollisions; //Field offset: 0x20

	public KinematicObjectObstacleSystem(PhysicsSceneModel physicsSceneModel, PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> kinematicVsCharacterSpecialCollisions, PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> kinematicVsVehicleSpecialCollisions) { }

	private void HandleKinematicVsCharacterCollisions() { }

	private void HandleKinematicVsObstacleCollision(KinematicObjectsControllerModel kinematicObjectsController, KinematicObjectModel kinematicObject, PhysicsBodyId anotherBodyId, ref BroadPhaseContactData broadPhaseContact, bool inverted) { }

	private void HandleKinematicVsVehicleCollisions() { }

	public override void Update(ITick tick) { }

}

