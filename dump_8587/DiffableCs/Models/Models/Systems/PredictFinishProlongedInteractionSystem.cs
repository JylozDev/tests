namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "prolongedInteractionModel"})]
public class PredictFinishProlongedInteractionSystem : System<ValueTuple`2<Int32, ProlongedInteractionModel>>
{
	private readonly CommonProlongedInteractionHandlersModel _commonProlongedInteractionHandlers; //Field offset: 0x38
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x40

	public PredictFinishProlongedInteractionSystem(CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	protected virtual void Tick(ITick tick) { }

}

