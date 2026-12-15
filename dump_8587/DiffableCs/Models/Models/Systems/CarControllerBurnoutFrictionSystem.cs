namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"burnoutSettings", "sleepTickData", "wheels", "wheelFrictionTickData", "wheelGroundTickData", "wheelLoadTickData", "wheelBurnoutStateTickData"})]
public class CarControllerBurnoutFrictionSystem : System<ValueTuple`3<CarBurnoutSettingsModel, VehicleSleepTickDataModel, ValueTuple`4<CarWheelFrictionTickDataModel, VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel, CarWheelBurnoutStateTickDataModel>[]>>
{

	public CarControllerBurnoutFrictionSystem() { }

	protected virtual void Tick(ITick tick) { }

}

