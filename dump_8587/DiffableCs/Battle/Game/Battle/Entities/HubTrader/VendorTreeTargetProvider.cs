namespace Game.Battle.Entities.HubTrader;

public class VendorTreeTargetProvider : TargetActionsProvider
{
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly VendorTreeTargetActions _actions; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30

	public VendorTreeTargetProvider(BattleModel battleModel, VendorTreeTargetActions actions, BattleScreenContent battleScreenContent) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

