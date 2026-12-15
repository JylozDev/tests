namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "bodyId", "driveInput", "handBrakeInput", "carDescription", "transmissionSettings", "transmission", "upgradesSettings", "upgradesSlots", "stateTickData", "burnoutTickData", "sleepTickData", "wheels", null, null, null, null, null, null, "wheelDescription", "wheelGroundTickData", "wheelFrictionTickData"})]
public class CarControllerWheelApplyInputSystem : System<ValueTuple`8<Int32, PhysicsBodyId, CarDriveInputModel, CarHandBrakeInputModel, CarDescription, CarTransmissionSettingsModel, CarTransmissionModel, ValueTuple`6<CarUpgradesSettingsModel, CarUpgradesSlotsModel, CarStateTickDataModel, CarBurnoutTickDataModel, VehicleSleepTickDataModel, ValueTuple`3<VehicleWheelDescription, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>>
{
	private const float _brakeSignChangeEps = 0,01; //Field offset: 0x0
	private const float _blockEps = 0,1; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly float _tickDeltaTime; //Field offset: 0x40
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x48
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x50

	public CarControllerWheelApplyInputSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private float AddAcceleration(float oldFakeAngularLinearVelocity, float signedAcceleration) { }

	private float AddBrake(float oldFakeAngularLinearVelocity, float signedBrake) { }

	private float CalculateAirResistanceAcceleration(PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarStateTickDataModel carStateTickData, CarHandling handling, CarTransmissionModel transmission) { }

	private float CalculateSignedAcceleration(CarStateTickDataModel carStateTickData, CarDriveInputModel driveInput, CarTransmissionSettingsModel transmissionSettings, CarTransmissionModel transmission, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlotsModel) { }

	private float CalculateSignedBrake(CarDriveInputModel driveInput, CarTransmissionSettingsModel transmissionSettings) { }

	protected virtual void Tick(ITick tick) { }

}

