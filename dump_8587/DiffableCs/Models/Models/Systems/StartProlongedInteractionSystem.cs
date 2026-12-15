namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "prolongedInteractionRequest", null, null, null})]
public class StartProlongedInteractionSystem : System<ValueTuple`2<Int32, RequestModel`1<ValueTuple`3<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, Int32>>>>
{
	private readonly CommonProlongedInteractionHandlersModel _commonProlongedInteractionHandlers; //Field offset: 0x38
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x40

	public StartProlongedInteractionSystem(CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	protected virtual void Tick(ITick tick) { }

}

