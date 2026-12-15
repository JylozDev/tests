namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"shotEvent", "fireModel", "indexRollback"})]
public class CollectHitBoxesInterpolateTimesSystem : System<ValueTuple`3<IEventModel, FireModel, IPrimitiveModel`1<Int64>>>
{
	private readonly WorldTickData _worldTickData; //Field offset: 0x38
	private readonly int _snapshotsHistorySize; //Field offset: 0x40

	public CollectHitBoxesInterpolateTimesSystem(WorldTickData worldTickData, int snapshotsHistorySize) { }

	protected virtual void Tick(ITick tick) { }

}

