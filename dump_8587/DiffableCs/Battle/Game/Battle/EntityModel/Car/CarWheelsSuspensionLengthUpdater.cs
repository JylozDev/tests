namespace Game.Battle.EntityModel.Car;

public class CarWheelsSuspensionLengthUpdater : LODUpdater
{
	private readonly CarClientModel _clientModel; //Field offset: 0x18
	private readonly VehicleSuspensionSettingsModel _suspensionSettings; //Field offset: 0x20
	private readonly float _speed; //Field offset: 0x28

	public CarWheelsSuspensionLengthUpdater(CarClientModel clientModel, VehicleSuspensionSettingsModel suspensionSettings) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateLeftWheelSpring(CarAxleClientModel carAxleClientModel, float value) { }

	private void UpdateRightWheelSpring(CarAxleClientModel carAxleClientModel, float value) { }

}

