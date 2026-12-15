namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"doorStateModel", "doorPhysicsModel", "stateChangedEvent"})]
public class DoorPhysicsStateSystem : System<ValueTuple`3<DoorStateModel, DoorPhysicsModel, IEventModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public DoorPhysicsStateSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

