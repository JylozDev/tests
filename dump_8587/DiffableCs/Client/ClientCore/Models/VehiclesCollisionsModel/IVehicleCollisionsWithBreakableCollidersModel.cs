namespace ClientCore.Models.VehiclesCollisionsModel;

public interface IVehicleCollisionsWithBreakableCollidersModel
{

	public void AddBreakableColliderCollision(PhysicsBodyId bodyId) { }

	public void Clear() { }

	public Enumerator<PhysicsBodyId> GetEnumerator() { }

}

