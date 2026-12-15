namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"steeringInput", "steering", "steeringSettings", "stateTickData", "burnoutTickData"})]
public class CarSteeringSystem : System<ValueTuple`5<CarSteeringInputModel, CarSteeringModel, CarSteeringSettingsModel, CarStateTickDataModel, CarBurnoutTickDataModel>>
{
	private const float _eps = 0,0001; //Field offset: 0x0
	private readonly float _tickDeltaTime; //Field offset: 0x38

	public CarSteeringSystem(float tickDeltaTime) { }

	private float GetSteeringSpeed(CarSteeringSettingsModel steeringSettings, CarStateTickDataModel stateTickData, CarBurnoutTickDataModel burnoutTickData) { }

	private float GetTargetSteeringAngle(CarSteeringInputModel steeringInput, CarSteeringModel steering, CarSteeringSettingsModel steeringSettings, CarStateTickDataModel stateTickData, CarBurnoutTickDataModel burnoutTickData) { }

	protected virtual void Tick(ITick tick) { }

}

