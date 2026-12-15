namespace Game.Battle.Entities.Car;

public class CarWheelSteeringOrientationEntityModelUpdater : LODUpdater
{
	private readonly CarClientModel _clientModel; //Field offset: 0x18
	private readonly VehicleSuspensionSettingsModel _suspensionSettings; //Field offset: 0x20
	private readonly CarViewDescription _viewDescription; //Field offset: 0x28

	public CarWheelSteeringOrientationEntityModelUpdater(CarClientModel clientModel, VehicleSuspensionSettingsModel suspensionSettings, CarViewDescription viewDescription) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateAxleCamber(CarAxleClientModel axleClientModel, in Quaternion centerOfMassOrientation) { }

	private void UpdateCamber(float pitch, float yaw, float roll) { }

	private void UpdateSteering(float steeringAngle) { }

}

