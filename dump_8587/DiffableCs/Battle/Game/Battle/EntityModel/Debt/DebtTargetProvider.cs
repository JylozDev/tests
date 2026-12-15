namespace Game.Battle.EntityModel.Debt;

public class DebtTargetProvider : TargetActionsProvider
{
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly DebtTargetActions _targetActions; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly NotificationError _notificationError; //Field offset: 0x40

	public DebtTargetProvider(BattleModel battleModel, BattleModeDescription battleMode, DebtTargetActions targetActions, BattleScreenContent battleScreenContent) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

