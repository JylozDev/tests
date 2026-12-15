namespace Game.Battle.EntityModel.Car.Wheel;

public class CarWheelPositionEntityViewUpdater : LODUpdater
{
	private readonly CarClientModel _clientModel; //Field offset: 0x18
	private readonly CarEntityView _view; //Field offset: 0x20

	public CarWheelPositionEntityViewUpdater(CarClientModel clientModel, CarEntityView view) { }

	private ValueTuple<Quaternion, Quaternion> CalculateWheelAndBrakeSupportOrientation(CarAxleClientModel axle, bool isLeft) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

