namespace Game.Battle.EntityModel.BankManager;

public class BankManagerTargetActions
{
	private readonly LocationBankManagerDescription _bankManager; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly CurrencyExchangeDialogModel _currencyExchangeDialogModel; //Field offset: 0x28
	private readonly OpenBankAccountDialogModel _openBankAccountDialogModel; //Field offset: 0x30
	private readonly LocalizedString _bankAccountDepositNotification; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TargetAction <OpenBankAccountAction>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <CurrencyExchangeAction>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <BankAccountDepositAction>k__BackingField; //Field offset: 0x50

	public TargetAction BankAccountDepositAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction CurrencyExchangeAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction OpenBankAccountAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BankManagerTargetActions(LocationBankManagerDescription bankManager, BattleScreenContent screenContent, GlobalModel globalModel, BattleModel battleModel) { }

	[CompilerGenerated]
	public TargetAction get_BankAccountDepositAction() { }

	[CompilerGenerated]
	public TargetAction get_CurrencyExchangeAction() { }

	[CompilerGenerated]
	public TargetAction get_OpenBankAccountAction() { }

	private void OnBankAccountDepositAction() { }

	private void OnCurrencyExchangeAction() { }

	private void OnOpenBankAccountAction() { }

	private void OnUnavailableAction(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

