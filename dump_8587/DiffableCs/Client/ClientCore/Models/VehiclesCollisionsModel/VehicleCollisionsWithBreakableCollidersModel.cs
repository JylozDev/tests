namespace ClientCore.Models.VehiclesCollisionsModel;

public class VehicleCollisionsWithBreakableCollidersModel : IVehicleCollisionsWithBreakableCollidersModel
{
	private readonly HashSet<PhysicsBodyId> _breakableColliderBodyIds; //Field offset: 0x10

	public VehicleCollisionsWithBreakableCollidersModel() { }

	public override void AddBreakableColliderCollision(PhysicsBodyId bodyId) { }

	public override void Clear() { }

	public override Enumerator<PhysicsBodyId> GetEnumerator() { }

}

