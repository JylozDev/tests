namespace Models.Models.WindowBlindsAffectedColliders;

public class WindowBlindsAffectedCollidersModel
{
	private readonly WindowBlindsModel _model; //Field offset: 0x10
	private readonly List<PhysicsBodyId> _bodies; //Field offset: 0x18

	public WindowBlindsAffectedCollidersModel(WindowBlindsModel model) { }

	public void AddCollider(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	public void AddDoor(PhysicsBodiesModel physicsBodiesModel, DoorModel door) { }

	public void Clear(PhysicsBodiesModel physicsBodiesModel) { }

}

