namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "carDescription", "carParking", "carParkingEvent", "seats", "linearVelocityModel", "stateTickData", "isPartialPrediction", null})]
public class CarParkingSystem : System<ValueTuple`8<PhysicsBodyId, CarDescription, CarParkingModel, IEventModel, VehicleSeatsModel, VelocityModel, CarStateTickDataModel, ValueTuple`1<Boolean>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarParkingSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

