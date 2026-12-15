namespace Models.Models.TimelineDataModel;

public class CarTimelineSubTickDataModel : ITimelineDataModel<CarTimelineSubTickData>
{
	private readonly VehicleTransformModel _transform; //Field offset: 0x10
	private readonly VelocityModel _linearVelocity; //Field offset: 0x18
	private readonly VelocityModel _angularVelocity; //Field offset: 0x20

	public CarTimelineSubTickDataModel(VehicleTransformModel transform, VelocityModel linearVelocity, VelocityModel angularVelocity) { }

	public override CarTimelineSubTickData Build() { }

}

