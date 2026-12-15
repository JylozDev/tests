namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "sleepTickData", "wheels", null, null, null})]
public class CarControllerWheelFrictionMaxPossibleForcesSystem : System<ValueTuple`3<Int32, VehicleSleepTickDataModel, ValueTuple`3<VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel, CarWheelFrictionTickDataModel>[]>>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x40
	private readonly float _invDt; //Field offset: 0x48

	public CarControllerWheelFrictionMaxPossibleForcesSystem(float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void Tick(ITick tick) { }

}

