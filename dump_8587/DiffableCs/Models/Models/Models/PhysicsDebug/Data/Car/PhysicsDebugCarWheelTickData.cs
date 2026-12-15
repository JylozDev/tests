namespace Models.Models.PhysicsDebug.Data.Car;

public class PhysicsDebugCarWheelTickData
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
	public float LinearVelocityAlongX; //Field offset: 0x50
	public float LinearVelocityAlongZ; //Field offset: 0x54
	public float FakeAngularLinearVelocity; //Field offset: 0x58
	public bool UseCombinedFrictionType; //Field offset: 0x5C
	public bool UseBlockedFrictionType; //Field offset: 0x5D
	public bool UseBurnoutFrictionType; //Field offset: 0x5E
	public float FrictionForwardSlipVelocity; //Field offset: 0x60
	public float FrictionLateralSlipVelocity; //Field offset: 0x64
	public float FrictionMaxLongForce; //Field offset: 0x68
	public float FrictionMaxLatForce; //Field offset: 0x6C
	public int SlipRatioType; //Field offset: 0x70
	public float SlipRatio; //Field offset: 0x74
	public int SlipRatioSign; //Field offset: 0x78

	public PhysicsDebugCarWheelTickData() { }

	public void Clear() { }

	public void CopyTo(PhysicsDebugCarWheelTickData copy) { }

}

