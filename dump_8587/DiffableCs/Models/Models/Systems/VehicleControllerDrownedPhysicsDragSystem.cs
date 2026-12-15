namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "waterTickData", "sleepTickData"})]
public class VehicleControllerDrownedPhysicsDragSystem : System<ValueTuple`3<PhysicsBodyId, VehicleWaterTickDataModel, VehicleSleepTickDataModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public VehicleControllerDrownedPhysicsDragSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

