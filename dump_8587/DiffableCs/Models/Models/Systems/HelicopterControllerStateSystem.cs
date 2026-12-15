namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"stateTickData", "sleepTickData", "wheels"})]
public class HelicopterControllerStateSystem : System<ValueTuple`3<HelicopterStateTickDataModel, VehicleSleepTickDataModel, VehicleWheelGroundTickDataModel[]>>
{

	public HelicopterControllerStateSystem() { }

	private HelicopterHandlingState CalculateHandlingState(int touchGroundWheelsCount) { }

	private int GetWheelsTouchGroundCount(VehicleWheelGroundTickDataModel[] wheels) { }

	protected virtual void Tick(ITick tick) { }

}

