namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

public class CargoProductionWorkbenchTargetProvider : TargetActionsProvider
{
	private readonly CargoProductionWorkbenchTargetActions _actions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly CargoProductionWorkbenchModel _model; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x38
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x40
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x48
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x50
	private readonly SettlementModel _settlementModel; //Field offset: 0x58
	private readonly ClanModel _clanModel; //Field offset: 0x60
	private readonly int _entityId; //Field offset: 0x68

	public CargoProductionWorkbenchTargetProvider(CargoProductionWorkbenchModel model, CargoProductionWorkbenchTargetActions actions, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private bool HasAccessTo(PlayerEntityModel player) { }

	private bool InvalidCommonConditions(PlayerEntityModel player, bool hasAccess, out LocalizedString notify) { }

	private bool IsClanMemberOwnerOfPlotSlot() { }

	private bool RequiresStopConfirmation(PlayerEntityModel player) { }

	private void ValidateOpenBuilder(PlayerEntityModel player, List<ITargetAction> actions) { }

	private void ValidatePutCargo(PlayerEntityModel player, List<ITargetAction> actions) { }

	private void ValidateStopProcess(PlayerEntityModel player, List<ITargetAction> actions) { }

}

