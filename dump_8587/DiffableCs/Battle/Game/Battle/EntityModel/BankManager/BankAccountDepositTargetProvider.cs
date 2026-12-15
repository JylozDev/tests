namespace Game.Battle.EntityModel.BankManager;

public class BankAccountDepositTargetProvider : TargetActionsProvider
{
	private readonly LocationBankManagerDescription _locationBankManagerDescription; //Field offset: 0x20
	private readonly BankManagerTargetActions _actions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48

	public BankAccountDepositTargetProvider(LocationBankManagerDescription locationBankManagerDescription, BankManagerTargetActions actions, IBattleEntitiesModel battleEntitiesModel, LocalizationKeys localizationKeys, INow now) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

