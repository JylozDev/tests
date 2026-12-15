namespace Models.Models.TickDataModels.Car.Wheel;

public class CarWheelFrictionTickDataModel
{
	public Curve LongFrictionCurve; //Field offset: 0x10
	public Curve LatFrictionCurve; //Field offset: 0x18
	public float LongFrictionStiffness; //Field offset: 0x20
	public float LatFrictionStiffness; //Field offset: 0x24
	public float BlockFrictionStiffness; //Field offset: 0x28
	public float LinearVelocityAlongX; //Field offset: 0x2C
	public float LinearVelocityAlongZ; //Field offset: 0x30
	public float FakeAngularLinearVelocity; //Field offset: 0x34
	public bool UseCombinedFrictionType; //Field offset: 0x38
	public bool UseBlockedFrictionType; //Field offset: 0x39
	public bool UseBurnoutFrictionType; //Field offset: 0x3A
	public float FrictionForceX; //Field offset: 0x3C
	public float FrictionForceY; //Field offset: 0x40
	public float FrictionForceZ; //Field offset: 0x44
	public float FrictionForwardSlipVelocity; //Field offset: 0x48
	public float FrictionLateralSlipVelocity; //Field offset: 0x4C
	public float FrictionMaxLongForce; //Field offset: 0x50
	public float FrictionMaxLatForce; //Field offset: 0x54
	public float SlipRatio; //Field offset: 0x58
	public int SlipRatioSign; //Field offset: 0x5C
	public float SlipAngle; //Field offset: 0x60
	public int SlipAngleSign; //Field offset: 0x64
	public float FrictionLongForce; //Field offset: 0x68
	public float FrictionLatForce; //Field offset: 0x6C

	public CarWheelFrictionTickDataModel() { }

}

