namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sleepTickData", "wheels"})]
public class VehicleControllerSuspensionLimitClearConstraintSystem : System<ValueTuple`2<VehicleSleepTickDataModel, VehicleWheelSuspensionLimitTickDataModel[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public VehicleControllerSuspensionLimitClearConstraintSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

