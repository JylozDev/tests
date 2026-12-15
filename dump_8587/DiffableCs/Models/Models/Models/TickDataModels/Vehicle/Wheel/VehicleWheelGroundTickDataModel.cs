namespace Models.Models.TickDataModels.Vehicle.Wheel;

public class VehicleWheelGroundTickDataModel
{
	public float GroundSearchCastLength; //Field offset: 0x10
	public float LargeSlopeGroundSurfaceAngleCos; //Field offset: 0x14
	public float MaxAngleFromWheelsToGroundSurfaceCos; //Field offset: 0x18
	public bool TakeLargeSlopeAsGround; //Field offset: 0x1C
	public bool GroundFound; //Field offset: 0x1D
	public bool IsGroundWithLargeSlope; //Field offset: 0x1E
	public PhysicsBodyId GroundBodyId; //Field offset: 0x20
	public float GroundContactPositionX; //Field offset: 0x28
	public float GroundContactPositionY; //Field offset: 0x2C
	public float GroundContactPositionZ; //Field offset: 0x30
	public float GroundContactNormalX; //Field offset: 0x34
	public float GroundContactNormalY; //Field offset: 0x38
	public float GroundContactNormalZ; //Field offset: 0x3C
	public float GroundContactDistance; //Field offset: 0x40
	public byte GroundContactSurfaceType; //Field offset: 0x44
	public readonly Single[] GroundOrientationMatrix; //Field offset: 0x48
	public bool IsTouchGround; //Field offset: 0x50

	public VehicleWheelGroundTickDataModel() { }

}

