namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "physicsDragSettings", "sleepTickData", "wheels"})]
public class CarControllerDragSystem : System<ValueTuple`4<PhysicsBodyId, CarPhysicsDragSettingsModel, VehicleSleepTickDataModel, VehicleWheelGroundTickDataModel[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerDragSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

