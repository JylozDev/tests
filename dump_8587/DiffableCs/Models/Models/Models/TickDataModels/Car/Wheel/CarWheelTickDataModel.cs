namespace Models.Models.TickDataModels.Car.Wheel;

public class CarWheelTickDataModel
{
	public readonly VehicleWheelGroundTickDataModel WheelGroundTickData; //Field offset: 0x10
	public readonly VehicleWheelLoadTickDataModel WheelLoadTickData; //Field offset: 0x18
	public readonly VehicleWheelLinkTickDataModel WheelLinkTickData; //Field offset: 0x20
	public readonly VehicleWheelSuspensionLimitTickDataModel WheelSuspensionLimitTickData; //Field offset: 0x28
	public readonly VehicleWheelSuspensionTickDataModel WheelSuspensionTickData; //Field offset: 0x30
	public readonly CarWheelFrictionTickDataModel WheelFrictionTickData; //Field offset: 0x38
	public readonly CarWheelBurnoutStateTickDataModel WheelBurnoutTickData; //Field offset: 0x40

	public CarWheelTickDataModel() { }

}

