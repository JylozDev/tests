namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sleepTickData", "wheels", "wheelFrictionTickData", "wheelGroundTickData", "wheelLoadTickData"})]
public class CarControllerBlockedFrictionSystem : System<ValueTuple`2<VehicleSleepTickDataModel, ValueTuple`3<CarWheelFrictionTickDataModel, VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel>[]>>
{

	public CarControllerBlockedFrictionSystem() { }

	protected virtual void Tick(ITick tick) { }

}

