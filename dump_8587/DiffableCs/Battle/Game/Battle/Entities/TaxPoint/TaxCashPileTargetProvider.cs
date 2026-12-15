namespace Game.Battle.Entities.TaxPoint;

public class TaxCashPileTargetProvider : TargetProvider
{
	private readonly TaxCashPileTargetActions _actions; //Field offset: 0x20
	private readonly SettlementCashModel _settlementCashModel; //Field offset: 0x28
	private readonly BattleModel _battleModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38

	public TaxCashPileTargetProvider(TaxCashPileTargetActions actions, SettlementCashModel settlementCashModel, BattleModel battleModel, UnavailableTargetActionsKeys unavailableKeys) { }

	private bool CanTakeMoney(PlayerEntityModel player) { }

	protected virtual ITargetAction GetTargetAction() { }

}

