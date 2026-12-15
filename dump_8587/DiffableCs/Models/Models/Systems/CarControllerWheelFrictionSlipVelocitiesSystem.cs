namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "sleepTickData", "wheels", null, null})]
public class CarControllerWheelFrictionSlipVelocitiesSystem : System<ValueTuple`3<Int32, VehicleSleepTickDataModel, ValueTuple`2<VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x40

	public CarControllerWheelFrictionSlipVelocitiesSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void Tick(ITick tick) { }

}

