namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "carDescription", "transformTickData", "sleepTickData"})]
public class CarControllerDownForceSystem : System<ValueTuple`4<PhysicsBodyId, CarDescription, VehicleTransformTickDataModel, VehicleSleepTickDataModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerDownForceSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

