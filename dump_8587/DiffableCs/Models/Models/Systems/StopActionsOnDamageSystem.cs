namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"damagedEvent", "characterInterruptModel"})]
public class StopActionsOnDamageSystem : System<ValueTuple`2<IEventModel, CharacterInterruptModel>>
{
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x38

	public StopActionsOnDamageSystem(IWorldInterruptModel worldInterruptModel) { }

	protected virtual void Tick(ITick tick) { }

}

