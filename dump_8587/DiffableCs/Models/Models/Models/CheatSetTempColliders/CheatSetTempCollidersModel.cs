namespace Models.Models.CheatSetTempColliders;

public class CheatSetTempCollidersModel
{
	private readonly List<PhysicsBodyId> _bodyIds; //Field offset: 0x10
	private readonly List<BoxColliderSerializerData> _boxes; //Field offset: 0x18
	private readonly ICollidersListSerializer _serializer; //Field offset: 0x20

	public CheatSetTempCollidersModel() { }

	private void AddBoxBody(PhysicsSceneModel physicsSceneModel, in Vector3 position, in Quaternion orientation, in Vector3 size) { }

	public void AddBoxCollider(PhysicsSceneModel physicsSceneModel, in Vector3 position, in Quaternion orientation, in Vector3 size) { }

	public void DeserializeAndApplyTempColliders(PhysicsSceneModel physicsSceneModel, Byte[] data) { }

	public void RemoveAllTempColliders(PhysicsSceneModel physicsSceneModel) { }

	public Byte[] SerializeAllTempColliders() { }

}

