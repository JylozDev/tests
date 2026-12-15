namespace Models.Physics.Utils.SpecialCollisionsData;

public struct VehicleVsBreakableColliderSpecialCollisionData
{
	public VehicleModel Vehicle; //Field offset: 0x0
	public BreakableColliderSetModel BreakableCollider; //Field offset: 0x8
	public PhysicsBodyId BreakableColliderBodyId; //Field offset: 0x10
	public int BroadPhaseContactId; //Field offset: 0x18

}

