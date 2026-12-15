namespace Models.Physics.Utils.SpecialCollisionsData;

public struct VehicleVsDoorSpecialCollisionData
{
	public VehicleModel Vehicle; //Field offset: 0x0
	public DoorModel Door; //Field offset: 0x8
	public PhysicsBodyId DoorBodyId; //Field offset: 0x10
	public int BroadPhaseContactId; //Field offset: 0x18

}

