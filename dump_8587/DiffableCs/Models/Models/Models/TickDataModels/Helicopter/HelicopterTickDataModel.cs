namespace Models.Models.TickDataModels.Helicopter;

public class HelicopterTickDataModel
{
	public readonly VehicleTransformTickDataModel TransformTickData; //Field offset: 0x10
	public readonly VehicleLinksTickDataModel LinksTickData; //Field offset: 0x18
	public readonly VehicleEngineTickDataModel EngineTickData; //Field offset: 0x20
	public readonly HelicopterStateTickDataModel StateTickData; //Field offset: 0x28
	public readonly VehicleSleepTickDataModel SleepTickData; //Field offset: 0x30
	public readonly VehicleWaterTickDataModel WaterTickData; //Field offset: 0x38

	public HelicopterTickDataModel() { }

}

