namespace Models.Models.PhysicsDebug.Data.Helicopter;

public class PhysicsDebugHelicopterWheelTickData
{
	public bool GroundFound; //Field offset: 0x10
	public float GroundContactDistance; //Field offset: 0x14
	public bool IsGroundWithLargeSlope; //Field offset: 0x18
	public float SpringLengthFromData; //Field offset: 0x1C
	public float SpringLengthCalculated; //Field offset: 0x20
	public float SpringContactDepth; //Field offset: 0x24
	public float SpringContactSpeed; //Field offset: 0x28
	public float ContactDepth; //Field offset: 0x2C
	public float ContactSpeed; //Field offset: 0x30
	public float Stiffness; //Field offset: 0x34
	public float Damper; //Field offset: 0x38
	public float LinkVelocityAlongSuspensionDirection; //Field offset: 0x3C
	public float IdleForce; //Field offset: 0x40
	public float StiffnessForce; //Field offset: 0x44
	public float DamperForce; //Field offset: 0x48
	public float TotalForce; //Field offset: 0x4C

	public PhysicsDebugHelicopterWheelTickData() { }

	public void Clear() { }

	public void CopyTo(PhysicsDebugHelicopterWheelTickData copy) { }

}

