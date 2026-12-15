namespace Game.Battle.Entities.Car;

public class CarWheelRollEntityModelUpdater : LODUpdater
{
	private readonly CarClientModel _clientModel; //Field offset: 0x18
	private readonly CarDescription _carDescription; //Field offset: 0x20
	private readonly VehicleSuspensionSettingsModel _suspensionSettings; //Field offset: 0x28
	private readonly CarViewDescription _viewDescription; //Field offset: 0x30

	public CarWheelRollEntityModelUpdater(CarClientModel clientModel, CarDescription carDescription, VehicleSuspensionSettingsModel suspensionSettings, CarViewDescription viewDescription) { }

	private float CalculateAxleRollAngularVelocity(CarWheelClientData leftWheelClientData, CarDriveInputModel driveInput, CarAxleClientModel axleClientModel, in Vector3 carWorldLinearVelocity, float wheelRadius, bool isWarped, bool isForward) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateAxleRoll(CarWheelClientData leftWheelClientData, CarClientData clientData, CarAxleClientModel axleClientModel, in Vector3 carWorldLinearVelocity, float wheelRadius, bool isForward) { }

}

