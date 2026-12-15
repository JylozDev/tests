namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "characterInterruptModel"})]
public class StopActionsOnMoveSystem : System<ValueTuple`2<Int32, CharacterInterruptModel>>
{
	private readonly WorldTickData _worldTickData; //Field offset: 0x38

	public StopActionsOnMoveSystem(WorldTickData worldTickData) { }

	protected virtual void Tick(ITick tick) { }

}

