namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchTargetProvider : TargetProvider
{
	private readonly CargoChargeWorkbenchTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly CargoChargeWorkbenchModel _model; //Field offset: 0x30
	private readonly long _publicId; //Field offset: 0x38
	private readonly int _entityId; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x48
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x50
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x58
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x60

	public CargoChargeWorkbenchTargetProvider(CargoChargeWorkbenchModel model, CargoChargeWorkbenchTargetActions targetActions, BattleModel battleModel, PublicIdModel publicId, UnavailableTargetActionsKeys unavailable) { }

	private LocalizedString GetCanHarvestInvalidNotification(PlayerEntityModel player) { }

	private LocalizedString GetCanOpenBuilderInvalidNotification(PlayerEntityModel player) { }

	private LocalizedString GetCanOpenInventoryInvalidNotification(PlayerEntityModel player) { }

	protected virtual ITargetAction GetTargetAction() { }

	private void UpdatePutCargoAction() { }

}

