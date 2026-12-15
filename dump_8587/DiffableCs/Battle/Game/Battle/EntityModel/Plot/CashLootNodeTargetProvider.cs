namespace Game.Battle.EntityModel.Plot;

internal class CashLootNodeTargetProvider : TargetActionsProvider
{
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly CashLootNodeTargetActions _targetActions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly IMoneyWorkbenchModel _moneyWorkbench; //Field offset: 0x38
	private readonly ClientMoneyWorkbenchModel _moneyWorkbenchModel; //Field offset: 0x40
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x48
	private readonly int _entityId; //Field offset: 0x50
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x58

	public CashLootNodeTargetProvider(ISettlementHelperModel settlementHelperModel, CashLootNodeTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, IMoneyWorkbenchModel moneyWorkbench, ClientMoneyWorkbenchModel moneyWorkbenchModel, IPartyMemberAccessModel partyMemberAccessModel, int entityId, LocalizationKeys localizationKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private void SetKnockoutValidity(TargetAction action, bool isKnockedOut) { }

	private void SetTakeCashValidity(TargetAction action, bool isKnockedOut, int dirtyAmount, PlayerEntityModel player) { }

}

