namespace Models.Models.TickDataModels.Car.Wheel;

public class CarWheelBurnoutStateTickDataModel
{
	public bool IsRotationAxis; //Field offset: 0x10
	public bool IsRotationAxisPair; //Field offset: 0x11
	public float RotationNormalX; //Field offset: 0x14
	public float RotationNormalY; //Field offset: 0x18
	public float RotationNormalZ; //Field offset: 0x1C

	public CarWheelBurnoutStateTickDataModel() { }

}

