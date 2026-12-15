namespace Game.Battle.EntityModel.Car.Wheel;

public class CarWheelTransformEntityModelUpdater : LODUpdater
{
	private readonly CarClientModel _clientModel; //Field offset: 0x18
	private readonly CarModel _model; //Field offset: 0x20
	private readonly CarViewDescription _viewDescription; //Field offset: 0x28

	public CarWheelTransformEntityModelUpdater(CarClientModel clientModel, CarModel model, CarViewDescription viewDescription) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateAxleTransform(VehicleWheelDescription leftWheelDescription, VehicleWheelDescription rightWheelDescription, CarAxleClientModel axleClientModel, float suspensionVerticalOffset) { }

	private void UpdateWheelsPosition(VehicleWheelDescription leftWheelDescription, VehicleWheelDescription rightWheelDescription, CarAxleClientModel axleClientModel, float suspensionVerticalOffset) { }

}

