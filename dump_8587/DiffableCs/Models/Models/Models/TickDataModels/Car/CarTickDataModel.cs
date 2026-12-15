namespace Models.Models.TickDataModels.Car;

public class CarTickDataModel
{
	public readonly VehicleTransformTickDataModel TransformTickData; //Field offset: 0x10
	public readonly VehicleLinksTickDataModel LinksTickData; //Field offset: 0x18
	public readonly CarStateTickDataModel StateTickData; //Field offset: 0x20
	public readonly VehicleSleepTickDataModel SleepTickData; //Field offset: 0x28
	public readonly CarBurnoutTickDataModel BurnoutTickData; //Field offset: 0x30
	public readonly VehicleWaterTickDataModel WaterTickData; //Field offset: 0x38
	public readonly VehicleEngineTickDataModel EngineTickData; //Field offset: 0x40

	public CarTickDataModel() { }

}

