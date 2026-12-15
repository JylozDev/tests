namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sleepTickData", "wheels", "wheelFrictionTickData", "wheelGroundTickData", "wheelLoadTickData"})]
public class CarControllerCombinedFrictionSystem : System<ValueTuple`2<VehicleSleepTickDataModel, ValueTuple`3<CarWheelFrictionTickDataModel, VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel>[]>>
{

	public CarControllerCombinedFrictionSystem() { }

	private ValueTuple<Single, Single> CalculateLateralFrictionForce(VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData, CarWheelFrictionTickDataModel wheelFrictionTickData) { }

	private ValueTuple<Single, Single> CalculateLongitudinalFrictionForce(VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData, CarWheelFrictionTickDataModel wheelFrictionTickData) { }

	private float ClampForce(float force, float maxForce) { }

	protected virtual void Tick(ITick tick) { }

}

