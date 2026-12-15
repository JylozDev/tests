namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"stateModel", "knockoutModel"})]
public class ClearAfterKnockoutDelaySystem : System<ValueTuple`2<IBattleCharacterStateModel, KnockoutModel>>
{

	public ClearAfterKnockoutDelaySystem() { }

	protected virtual void Tick(ITick tick) { }

}

