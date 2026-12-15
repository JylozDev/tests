namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"interactModel", "interactRequestModel", "battleCharacterModel", "useEntityRequestModel", null, null})]
public class InteractSystem : System<ValueTuple`4<InteractModel, RequestModel`1<Int32>, BattleCharacterModel, RequestModel`1<ValueTuple`2<UseEntityCommandDescription, Int32>>>>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x40

	public InteractSystem(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel) { }

	private void InteractRequestCheck(RequestModel<Int32> interactRequestModel, long now, InteractModel interactModel, BattleCharacterModel battleCharacterModel) { }

	protected virtual void Tick(ITick tick) { }

	private void UseEntityRequestCheck(RequestModel<ValueTuple`2<UseEntityCommandDescription, Int32>> useEntityRequestModel, long now, BattleCharacterModel battleCharacterModel) { }

}

