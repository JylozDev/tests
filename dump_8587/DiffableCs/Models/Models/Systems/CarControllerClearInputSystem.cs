namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"driveInput", "steeringInput", "handBrakeInput", "burnoutInput"})]
public class CarControllerClearInputSystem : System<ValueTuple`4<CarDriveInputModel, CarSteeringInputModel, CarHandBrakeInputModel, CarBurnoutInputModel>>
{

	public CarControllerClearInputSystem() { }

	protected virtual void Tick(ITick tick) { }

}

