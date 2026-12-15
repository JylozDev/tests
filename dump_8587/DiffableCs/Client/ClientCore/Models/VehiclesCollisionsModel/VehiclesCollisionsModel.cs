namespace ClientCore.Models.VehiclesCollisionsModel;

public class VehiclesCollisionsModel : IVehiclesCollisionsModel
{
	private const float _lowVelocityBottomLimit = 5; //Field offset: 0x0
	private const float _highVelocityBottomLimit = 15; //Field offset: 0x0
	private const float _scratchSqrVelocityBottomLimit = 9; //Field offset: 0x0
	private const int _collisionPointsStartCapacity = 8; //Field offset: 0x0
	private readonly Dictionary<PhysicsBodyId, Int32> _bodyIdToCollisionPointsIndex; //Field offset: 0x10
	private PhysicsListData<VehicleCollisionPointData>[] _collisionPoints; //Field offset: 0x18

	public override int VehiclesWithCollisionPointsCount
	{
		 get { } //Length: 201
	}

	public VehiclesCollisionsModel() { }

	private void AddCollisionPoint(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, float linearVelocityTowardsEachOther, float sqrLinearVelocitySideEachOther, in ManifoldPoint manifoldPoint, bool inverse) { }

	public void AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, in Vector3 vehicleCenterOfMassPosition, in Vector3 vehicleLinearVelocity, in Vector3 vehicleAngularVelocity, in ManifoldPoint manifoldPoint, bool inverse) { }

	public void AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, in Vector3 vehicleCenterOfMassPosition1, in Vector3 vehicleLinearVelocity1, in Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, in Vector3 vehicleCenterOfMassPosition2, in Vector3 vehicleLinearVelocity2, in Vector3 vehicleAngularVelocity2, in ManifoldPoint manifoldPoint) { }

	public override void Clear() { }

	public override void ClearVehicleCollisionPoints(PhysicsBodyId vehicleBodyId) { }

	private override void ClientCore.Models.VehiclesCollisionsModel.IVehiclesCollisionsModel.AddVehicleDefaultCollision(PhysicsBodyId vehicleBodyId, PhysicsBodyId anotherBodyId, in Vector3 vehicleCenterOfMassPosition, in Vector3 vehicleLinearVelocity, in Vector3 vehicleAngularVelocity, in ManifoldPoint manifoldPoint, bool inverse) { }

	private override void ClientCore.Models.VehiclesCollisionsModel.IVehiclesCollisionsModel.AddVehicleVehicleCollision(PhysicsBodyId vehicleBodyId1, in Vector3 vehicleCenterOfMassPosition1, in Vector3 vehicleLinearVelocity1, in Vector3 vehicleAngularVelocity1, PhysicsBodyId vehicleBodyId2, in Vector3 vehicleCenterOfMassPosition2, in Vector3 vehicleLinearVelocity2, in Vector3 vehicleAngularVelocity2, in ManifoldPoint manifoldPoint) { }

	public override int get_VehiclesWithCollisionPointsCount() { }

	public override bool TryGetVehicleCollisionPoints(PhysicsBodyId vehicleBodyId, out ReadOnlySpan<VehicleCollisionPointData>& collisionPoints) { }

}

