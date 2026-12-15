namespace Models.Models.DoorPhysics;

public class DoorPhysicsModel
{
	private readonly DescriptionModel<LocationDoorBaseDescription> _description; //Field offset: 0x10
	private readonly Dictionary<DoorColliderDescription, PhysicsBodyId> _colliderToBody; //Field offset: 0x18
	private readonly Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> _breakableColliderToBody; //Field offset: 0x20
	private readonly List<ValueTuple`3<PhysicsBodyId, Vector3, Quaternion>> _collidersData; //Field offset: 0x28

	public DoorPhysicsModel(DescriptionModel<LocationDoorBaseDescription> description, Dictionary<DoorColliderDescription, PhysicsBodyId> colliderToBody, Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> breakableColliderToBody) { }

	private void CollectDoorPartCollidersData(DoorPartDescription doorPartDescription) { }

	private void SetClosed(PhysicsSceneModel physicsSceneModel) { }

	private void SetOpened(PhysicsSceneModel physicsSceneModel, DoorStateDescription doorStateDescription) { }

	private void SetSlideDoorPartPositionAndRotation(PhysicsSceneModel physicsSceneModel, DoorPartDescription doorPartDescription, Vector3 localOffset) { }

	private void SetSwingDoorPartPositionAndRotation(PhysicsSceneModel physicsSceneModel, DoorPartDescription doorPartDescription, Quaternion targetLocalRotation) { }

	public void SyncPhysicsWithState(PhysicsSceneModel physicsSceneModel, DoorStateDescription doorState) { }

}

