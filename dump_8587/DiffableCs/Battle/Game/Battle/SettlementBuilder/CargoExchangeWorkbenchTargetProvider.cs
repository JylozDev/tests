namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchTargetProvider : TargetProvider
{
	private readonly CargoExchangeWorkbenchTargetActions _targetActions; //Field offset: 0x20
	private readonly CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x38
	private readonly long _publicId; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x48
	private readonly UnityRaycastTargetOptions _options; //Field offset: 0x50
	private readonly int _entityId; //Field offset: 0x58
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x60

	public CargoExchangeWorkbenchTargetProvider(CargoExchangeWorkbenchTargetActions targetActions, CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, IBattleEntitiesModel battleEntitiesModel, ISettlementHelperModel settlementHelperModel, long publicId, UnavailableTargetActionsKeys unavailable, IPartyMemberAccessModel partyMemberAccessModel) { }

	private ValueTuple<LocalizedString, Boolean> GetCanOpenBuilderInvalidNotification() { }

	private ValueTuple<LocalizedString, Boolean> GetPutCargoOnWorkbenchValidation() { }

	protected virtual ITargetAction GetTargetAction() { }

}

