namespace ClientCore.Models.VehiclesCollisionsModel;

public struct VehicleCollisionPointData
{
	public Vector3 WorldPositionOnVehicle; //Field offset: 0x0
	public Vector3 LocalPositionOnVehicle; //Field offset: 0xC
	public Vector3 WorldNormalOnAnotherBody; //Field offset: 0x18
	public PhysicsBodyId AnotherBodyId; //Field offset: 0x24
	public byte AnotherBodySurfaceType; //Field offset: 0x2C
	public bool LowVelocityContact; //Field offset: 0x2D
	public bool HighVelocityContact; //Field offset: 0x2E
	public bool ScratchContact; //Field offset: 0x2F

}

