namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "requestModel", "cargoModel", "validationModel"})]
public class PredictPutCargoInInventorySystem : System<ValueTuple`4<Int32, RequestModel`1<Int32>, CharacterCargoModel, CharacterValidationModel>>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x40
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x48
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x50
	private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel; //Field offset: 0x58
	private readonly Dictionary<Int32, VehicleModel> _vehicles; //Field offset: 0x60
	private readonly Dictionary<Int32, CargoOpenWorkbenchModel> _cargoOpenWorkbenches; //Field offset: 0x68
	private readonly Dictionary<Int32, CargoExchangeWorkbenchModel> _cargoExchangeWorkbenches; //Field offset: 0x70
	private readonly Dictionary<Int32, ShelvingModel> _shelvings; //Field offset: 0x78
	private readonly Dictionary<Int32, CargoChargeWorkbenchModel> _cargoChargeWorkbenches; //Field offset: 0x80

	public PredictPutCargoInInventorySystem(WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel) { }

	private bool CheckPutCargo(int targetEntityId, int characterEntityId, CargoDescription cargo) { }

	private bool HasEmptySlot(CargoInventoryModel cargoInventoryModel) { }

	protected virtual void Tick(ITick tick) { }

}

