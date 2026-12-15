namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchTargetProvider : TargetProvider
{
	private readonly CargoOpenWorkbenchTargetActions _targetActions; //Field offset: 0x20
	private readonly CargoOpenWorkbenchModel _cargoOpenWorkbenchModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x38
	private readonly long _publicId; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x48
	private readonly CargoOpenWorkbenchViewDescriptions _workbenchViewDescriptions; //Field offset: 0x50
	private readonly UnityRaycastTargetOptions _options; //Field offset: 0x58
	private readonly int _entityId; //Field offset: 0x60
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x68

	public CargoOpenWorkbenchTargetProvider(CargoOpenWorkbenchTargetActions targetActions, CargoOpenWorkbenchModel cargoOpenWorkbenchModel, IBattleEntitiesModel battleEntitiesModel, ISettlementHelperModel settlementHelperModel, long publicId, UnavailableTargetActionsKeys unavailable, CargoOpenWorkbenchViewDescriptions workbenchViewDescriptions, IPartyMemberAccessModel partyMemberAccessModel) { }

	private LocalizedString GetCanOpenBuilderInvalidNotification() { }

	private ValueTuple<LocalizedString, Boolean> GetPutCargoOnWorkbenchValidation() { }

	protected virtual ITargetAction GetTargetAction() { }

}

