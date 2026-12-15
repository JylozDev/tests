namespace Models.Models.TickDataModels.Helicopter.Wheel;

public class HelicopterWheelTickDataModel
{
	public readonly VehicleWheelGroundTickDataModel WheelGroundTickData; //Field offset: 0x10
	public readonly VehicleWheelLinkTickDataModel WheelLinkTickData; //Field offset: 0x18
	public readonly VehicleWheelSuspensionTickDataModel WheelSuspensionTickData; //Field offset: 0x20
	public readonly VehicleWheelSuspensionLimitTickDataModel WheelSuspensionLimitTickData; //Field offset: 0x28
	public readonly VehicleWheelLoadTickDataModel WheelLoadTickData; //Field offset: 0x30
	public readonly HelicopterWheelFrictionTickDataModel WheelFrictionTickData; //Field offset: 0x38

	public HelicopterWheelTickDataModel() { }

}

