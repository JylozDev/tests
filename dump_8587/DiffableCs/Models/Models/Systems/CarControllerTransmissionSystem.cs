namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "handling", "transmission", "transmissionSettings", "upgradesSettings", "upgradesSlots", "driveInput", "sleepTickData", null})]
public class CarControllerTransmissionSystem : System<ValueTuple`8<PhysicsBodyId, CarHandling, CarTransmissionModel, CarTransmissionSettingsModel, CarUpgradesSettingsModel, CarUpgradesSlotsModel, CarDriveInputModel, ValueTuple`1<VehicleSleepTickDataModel>>>
{
	private enum TransmissionCommand : int
	{
		Null = 0,
		StartShiftGear = 1,
		InstantShiftGear = 2,
	}

	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerTransmissionSystem(PhysicsSceneModel physicsSceneModel) { }

	private TransmissionCommand GetTransmissionCommand(long now, PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarHandling handling, CarTransmissionModel transmission, CarTransmissionSettingsModel transmissionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	private void ShiftGearAction(PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarHandling handling, CarTransmissionModel transmission, CarTransmissionSettingsModel transmissionSettings) { }

	private void ShiftGearProcess(long now, PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarHandling handling, CarTransmissionModel transmission, CarTransmissionSettingsModel transmissionSettings) { }

	private void StartShiftGearProcess(long now, CarTransmissionModel transmission) { }

	protected virtual void Tick(ITick tick) { }

}

