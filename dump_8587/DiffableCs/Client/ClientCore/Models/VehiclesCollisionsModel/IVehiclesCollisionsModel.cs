namespace ClientCore.Models.VehiclesCollisionsModel;

public interface IVehiclesCollisionsModel
{

	public int VehiclesWithCollisionPointsCount
	{
		 get { } //Length: 0
	}

	public void AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, in Vector3 vehicleCenterOfMassPosition, in Vector3 vehicleLinearVelocity, in Vector3 vehicleAngularVelocity, in ManifoldPoint manifoldPoint, bool inverse) { }

	public void AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, in Vector3 vehicleCenterOfMassPosition1, in Vector3 vehicleLinearVelocity1, in Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, in Vector3 vehicleCenterOfMassPosition2, in Vector3 vehicleLinearVelocity2, in Vector3 vehicleAngularVelocity2, in ManifoldPoint manifoldPoint) { }

	public void Clear() { }

	public void ClearVehicleCollisionPoints(PhysicsBodyId vehicleBodyId) { }

	public int get_VehiclesWithCollisionPointsCount() { }

	public bool TryGetVehicleCollisionPoints(PhysicsBodyId vehicleBodyId, out ReadOnlySpan<VehicleCollisionPointData>& collisionPoints) { }

}

