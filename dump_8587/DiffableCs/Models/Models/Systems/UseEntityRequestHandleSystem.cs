namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "useEntityRequestModel", "role", "breakColliderModel", "putCargoInInventoryRequest", "cargoProductionWorkbenchInputRequest", "prolongedInteractionRequest", "interruptModel", null, null, null, null, null, null, null, null})]
public class UseEntityRequestHandleSystem : System<ValueTuple`8<Int32, RequestModel`1<ValueTuple`2<UseEntityCommandDescription, Int32>>, IPrimitiveModel`1<PlayerRoleDescription>, BreakColliderModel, RequestModel`1<Int32>, RequestModel`1<ValueTuple`2<CargoProductionWorkbenchInputDescription, Int32>>, RequestModel`1<ValueTuple`3<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, Int32>>, ValueTuple`1<CharacterInterruptModel>>>
{
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x38
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x40
	private readonly BattleModeDescription _battleMode; //Field offset: 0x48
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x50
	private readonly Dictionary<Int32, OpenCloseRequestModel> _openCloseRequests; //Field offset: 0x58
	private readonly Dictionary<Int32, EnterLeaveVehicleRequestModel> _enterLeaveVehicleRequests; //Field offset: 0x60
	private readonly Dictionary<Int32, ShelvingModel> _shelvings; //Field offset: 0x68
	private readonly Dictionary<Int32, CargoExchangerModel> _cargoExchangers; //Field offset: 0x70
	private readonly Dictionary<Int32, BreachEntityModel> _breachEntities; //Field offset: 0x78
	private readonly Dictionary<Int32, CargoOpenWorkbenchModel> _cargoOpenWorkbenches; //Field offset: 0x80
	private readonly Dictionary<Int32, CargoExchangeWorkbenchModel> _cargoExchangeWorkbenches; //Field offset: 0x88
	private readonly Dictionary<Int32, LocationDoorModel> _locationDoors; //Field offset: 0x90
	private readonly Dictionary<Int32, VehicleModel> _vehicles; //Field offset: 0x98
	private readonly Dictionary<Int32, IPlotVehicleModel> _plotVehicles; //Field offset: 0xA0
	private readonly Dictionary<Int32, CargoProductionWorkbenchModel> _cargoProductionWorkbenches; //Field offset: 0xA8
	private readonly Dictionary<Int32, CargoChargeWorkbenchModel> _cargoChargeWorkbenches; //Field offset: 0xB0
	private readonly CommonProlongedInteractionHandlersModel _commonProlongedInteractionHandlers; //Field offset: 0xB8
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0xC0

	public UseEntityRequestHandleSystem(WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel, BattleModeDescription battleMode, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers, IWorldInterruptModel worldInterruptModel) { }

	private bool CanOpenCloseEntity(int characterId, int useEntityId, out OpenCloseRequestModel openCloseRequestModel) { }

	private EnterLeaveVehicleInputDescription GetEnterLeaveVehicleInput(UseEntityCommandDescription command) { }

	private OpenCloseInputDescription GetOpenCloseInput(UseEntityCommandDescription command) { }

	protected virtual void Tick(ITick tick) { }

}

