namespace Game.Battle.Entities.Car;

public class CarWheelRpmEntityModelUpdater : LODUpdater
{
	private readonly CarClientModel _clientModel; //Field offset: 0x18
	private readonly CarDescription _carDescription; //Field offset: 0x20
	private readonly VehicleSuspensionSettingsModel _suspensionSettings; //Field offset: 0x28
	private readonly CarUpgradesSlotsModel _upgradesSlots; //Field offset: 0x30
	private readonly CarViewDescription _viewDescription; //Field offset: 0x38
	private readonly ISetNow _now; //Field offset: 0x40

	public CarWheelRpmEntityModelUpdater(CarClientModel clientModel, CarDescription carDescription, VehicleSuspensionSettingsModel suspensionSettings, CarUpgradesSlotsModel upgradesSlots, CarViewDescription viewDescription, ISetNow now) { }

	private float CalculateAxleRpm(CarDriveInputModel driveInput, CarAxleClientModel axleClientModel, in Vector3 carWorldLinearVelocity, float wheelRadius, bool isForward) { }

	private float GetRpmByTime(CarAxleClientModel axleClientModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

