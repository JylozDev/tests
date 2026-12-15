namespace Game.Battle.EntityModel.CashWithdrawal;

public class CashWithdrawalTargetProvider : TargetActionsProvider
{
	private readonly LocationCashWithdrawalDescription _locationCashWithdrawalDescription; //Field offset: 0x20
	private readonly CashWithdrawalTargetActions _actions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly NotificationError _notificationError; //Field offset: 0x38
	private readonly LocationEventModel _locationEventModel; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x50
	private readonly bool _hideTakeCashActionWhileHasNotBankAccount; //Field offset: 0x58

	public virtual bool IsCashWithdrawalTargetProviderCrutch
	{
		 get { } //Length: 3
	}

	public CashWithdrawalTargetProvider(LocationCashWithdrawalDescription locationCashWithdrawalDescription, CashWithdrawalTargetActions actions, IBattleEntitiesModel battleEntitiesModel, LocalizationKeys localizationKeys, LocationEventModel locationEventModel, INow now, bool hideTakeCashActionWhileHasNotBankAccount) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	public virtual bool get_IsCashWithdrawalTargetProviderCrutch() { }

}

