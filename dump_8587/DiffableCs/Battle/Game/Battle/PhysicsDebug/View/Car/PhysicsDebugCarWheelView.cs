namespace Game.Battle.PhysicsDebug.View.Car;

public class PhysicsDebugCarWheelView : MonoBehaviour
{
	public Vector3 LinearVelocityAtLink; //Field offset: 0x20
	public float LinearVelocityAtLinkAlongLinkDirection; //Field offset: 0x2C
	[Space]
	public bool GroundFound; //Field offset: 0x30
	public float GroundContactDistance; //Field offset: 0x34
	[Space]
	public float SpringLengthFromData; //Field offset: 0x38
	public float SpringLengthCalculated; //Field offset: 0x3C
	[Space]
	public float SpringContactDepth; //Field offset: 0x40
	public float SpringContactSpeed; //Field offset: 0x44
	[Space]
	public float ContactDepth; //Field offset: 0x48
	public float ContactSpeed; //Field offset: 0x4C
	public float Stiffness; //Field offset: 0x50
	public float Damper; //Field offset: 0x54
	[Space]
	public float LinkVelocityAlongSuspensionDirection; //Field offset: 0x58
	[Space]
	public float IdleForce; //Field offset: 0x5C
	public float StiffnessForce; //Field offset: 0x60
	public float DamperForce; //Field offset: 0x64
	public float TotalForce; //Field offset: 0x68
	[Space]
	public float LinearVelocityAlongX; //Field offset: 0x6C
	public float LinearVelocityAlongZ; //Field offset: 0x70
	[Space]
	public float FakeAngularLinearVelocity; //Field offset: 0x74
	[Space]
	public bool UseCombinedFrictionType; //Field offset: 0x78
	public bool UseBlockedFrictionType; //Field offset: 0x79
	public bool UseBurnoutFrictionType; //Field offset: 0x7A
	[Space]
	public float FrictionForwardSlipVelocity; //Field offset: 0x7C
	public float FrictionLateralSlipVelocity; //Field offset: 0x80
	[Space]
	public float FrictionMaxLongForce; //Field offset: 0x84
	public float FrictionMaxLatForce; //Field offset: 0x88
	[Space]
	public int SlipRatioType; //Field offset: 0x8C
	public float SlipRatio; //Field offset: 0x90
	public int SlipRatioSign; //Field offset: 0x94

	public PhysicsDebugCarWheelView() { }

}

