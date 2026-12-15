namespace Game.Battle.Entities.Car;

public class CarDriverLookAtRearviewMirrorModelUpdater : LODUpdater
{
	private readonly CarDriveInputModel _driveInputModel; //Field offset: 0x18
	private readonly VehicleTransformModel _carTransformModel; //Field offset: 0x20
	private readonly VelocityModel _velocityModel; //Field offset: 0x28
	private readonly IPrimitiveModel<CarMoveInputDescription> _carInput; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38

	public CarDriverLookAtRearviewMirrorModelUpdater(CarDriveInputModel driveInputModel, VehicleTransformModel carTransformModel, VelocityModel velocityModel, IPrimitiveModel<CarMoveInputDescription> carInput, INow now) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

