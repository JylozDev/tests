namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "request", "cargo", "validationModel", null, null})]
public class PredictCargoProductionWorkbenchInputSystem : System<ValueTuple`4<Int32, RequestModel`1<ValueTuple`2<CargoProductionWorkbenchInputDescription, Int32>>, CharacterCargoModel, CharacterValidationModel>>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x40
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x48

	public PredictCargoProductionWorkbenchInputSystem(WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	private void SetRecipeFromCargo(int characterEntityId, CargoProductionWorkbenchModel workbench, CharacterCargoModel cargo) { }

	protected virtual void Tick(ITick tick) { }

	private void UnsetRecipe() { }

}

