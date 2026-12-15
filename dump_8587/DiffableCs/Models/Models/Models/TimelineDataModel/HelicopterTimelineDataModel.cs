namespace Models.Models.TimelineDataModel;

public class HelicopterTimelineDataModel : ITimelineDataModel<HelicopterTimelineData>
{
	private readonly VehicleTransformModel _transform; //Field offset: 0x10
	private readonly VelocityModel _linearVelocity; //Field offset: 0x18
	private readonly VelocityModel _angularVelocity; //Field offset: 0x20
	private readonly VehicleEngineModel _engine; //Field offset: 0x28
	private readonly HelicopterThrustInputModel _thrustInput; //Field offset: 0x30
	private readonly HelicopterWheelsModel _wheels; //Field offset: 0x38
	private readonly VehicleSleepModel _sleep; //Field offset: 0x40
	private readonly VehicleWaterModel _water; //Field offset: 0x48

	public HelicopterTimelineDataModel(VehicleTransformModel transform, VelocityModel linearVelocity, VelocityModel angularVelocity, VehicleEngineModel engine, HelicopterThrustInputModel thrustInput, HelicopterWheelsModel wheels, VehicleSleepModel sleep, VehicleWaterModel water) { }

	public override HelicopterTimelineData Build() { }

}

