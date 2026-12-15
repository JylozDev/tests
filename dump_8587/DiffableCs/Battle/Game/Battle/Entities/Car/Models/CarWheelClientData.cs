namespace Game.Battle.Entities.Car.Models;

public class CarWheelClientData
{
	public VehicleWheelDescription Description; //Field offset: 0x10
	public float SpringLength; //Field offset: 0x18
	public bool IsTouchGround; //Field offset: 0x1C
	public byte GroundSurfaceType; //Field offset: 0x1D
	public float SlipRatio; //Field offset: 0x20
	public int SlipRatioSign; //Field offset: 0x24
	public float SlipAngle; //Field offset: 0x28
	public int SlipAngleSign; //Field offset: 0x2C

	public CarWheelClientData() { }

}

