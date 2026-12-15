namespace Models.Models.TimelineDataModel;

public class CarTimelineTickDataModel : ITimelineDataModel<CarTimelineTickData>
{
	private readonly ICarWheelsModel _wheels; //Field offset: 0x10
	private readonly IPrimitiveModel<Boolean> _isStuckInSurface; //Field offset: 0x18
	private readonly IPrimitiveModel<Boolean> _isAvailableToFlip; //Field offset: 0x20
	private readonly IPrimitiveModel<Boolean> _burnout; //Field offset: 0x28
	private readonly VehicleSleepModel _sleep; //Field offset: 0x30
	private readonly CarParkingModel _parking; //Field offset: 0x38
	private readonly CarSteeringModel _steering; //Field offset: 0x40
	private readonly IPrimitiveModel<Boolean> _isWarped; //Field offset: 0x48
	private readonly VehicleWaterModel _water; //Field offset: 0x50
	private readonly VehicleEngineModel _engine; //Field offset: 0x58

	public CarTimelineTickDataModel(ICarWheelsModel wheels, IPrimitiveModel<Boolean> isStuckInSurface, IPrimitiveModel<Boolean> isAvailableToFlip, IPrimitiveModel<Boolean> burnout, VehicleSleepModel sleep, CarParkingModel parking, CarSteeringModel steering, IPrimitiveModel<Boolean> isWarped, VehicleWaterModel water, VehicleEngineModel engine) { }

	public override CarTimelineTickData Build() { }

	private static CarWheelTimelineTickData BuildWheel(ICarWheelModel wheel) { }

}

