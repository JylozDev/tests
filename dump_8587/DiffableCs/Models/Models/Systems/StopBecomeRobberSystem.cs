namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"becomeRobberModel", "selectNotEmptyQuickSlotEvent"})]
public class StopBecomeRobberSystem : System<ValueTuple`2<BecomeRobberModel, IEventModel>>
{

	public StopBecomeRobberSystem() { }

	protected virtual void Tick(ITick tick) { }

}

