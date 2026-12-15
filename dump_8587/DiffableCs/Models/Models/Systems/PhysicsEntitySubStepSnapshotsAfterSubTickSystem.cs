namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "subStepSnapshots"})]
public class PhysicsEntitySubStepSnapshotsAfterSubTickSystem : System<ValueTuple`2<PhysicsBodyId, PhysicsEntitySubStepSnapshotsModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public PhysicsEntitySubStepSnapshotsAfterSubTickSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

