namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "tireFrictionSettings", "sleepTickData", "burnoutTickData", "wheels", "isPartialPrediction", "wheelGroundTickData", "wheelFrictionTickData", "wheelSlipRatioModel", "wheelSlipAngleModel"})]
public class CarControllerCalculateSlipParamsSystem : System<ValueTuple`6<Int32, CarTireFrictionSettingsModel, VehicleSleepTickDataModel, CarBurnoutTickDataModel, ValueTuple`4<VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel, VehicleWheelSlipRatioModel, VehicleWheelSlipAngleModel>[], Boolean>>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x40

	public CarControllerCalculateSlipParamsSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private void CalculateAirSlipAngle(out float slipAngle, out int slipAngleSign) { }

	private void CalculateAirSlipRatio(PhysicsDebugCarWheelTickData physicsDebugWheel, out float slipRatio, out int slipRatioSign) { }

	private void CalculateDefaultSlipAngle(CarWheelFrictionTickDataModel wheelFrictionTickData, out float slipAngle, out int slipAngleSign) { }

	private void CalculateDefaultSlipRatio(int wheelIndex, CarWheelFrictionTickDataModel wheelFrictionTickData, CarTireFrictionSettingsModel tireFrictionSettings, PhysicsDebugCarWheelTickData physicsDebugWheel, CarBurnoutTickDataModel burnoutTickData, out float slipRatio, out int slipRatioSign) { }

	private void CalculateSleepingSlipAngle(out float slipAngle, out int slipAngleSign) { }

	private void CalculateSleepingSlipRatio(int wheelIndex, CarTireFrictionSettingsModel tireFrictionSettings, PhysicsDebugCarWheelTickData physicsDebugWheel, CarBurnoutTickDataModel burnoutTickData, out float slipRatio, out int slipRatioSign) { }

	protected virtual void Tick(ITick tick) { }

}

