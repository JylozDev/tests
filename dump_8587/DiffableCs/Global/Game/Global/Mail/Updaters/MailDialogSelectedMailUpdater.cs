namespace Game.Global.Mail.Updaters;

public class MailDialogSelectedMailUpdater : IUpdater
{
	private readonly MailboxModel _mailboxModel; //Field offset: 0x10
	private readonly MailDialogModel _dialogModel; //Field offset: 0x18
	private readonly MailDialogView _view; //Field offset: 0x20
	private readonly MailViewDescriptions _mailViewDescriptions; //Field offset: 0x28
	private readonly IMailClaimAttachmentsStrategy _claimAttachmentsStrategy; //Field offset: 0x30
	private readonly MailAttachmentOwnedSkins _ownedSkins; //Field offset: 0x38
	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x40
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x48
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x50
	private readonly PointerButtonsItemModel _tooltipItemsModel; //Field offset: 0x58
	private readonly IComponentInstantiateContent<MailDialogErrorLabelView> _errorLabelContent; //Field offset: 0x60
	private readonly List<IDisposableContent`1<MailDialogErrorLabelView>> _currencyErrors; //Field offset: 0x68
	private readonly List<IDisposableContent`1<MailDialogErrorLabelView>> _itemsErrors; //Field offset: 0x70
	private readonly List<MailItemContext> _allContexts; //Field offset: 0x78
	private int _shownMailId; //Field offset: 0x80
	private long _wasMailboxChangeTs; //Field offset: 0x88
	private bool _wasCanClaimAttachmentsHere; //Field offset: 0x90
	private bool _wasCanClaimAttachmentsNow; //Field offset: 0x91
	private bool _wasCanClaimSomethingNow; //Field offset: 0x92
	private bool _wasHasBankAccount; //Field offset: 0x93
	private ulong _wasClaimedMask; //Field offset: 0x98

	public MailDialogSelectedMailUpdater(MailboxModel mailboxModel, MailDialogModel dialogModel, MailDialogView view, GlobalScreenContent globalScreenContent, MailAttachmentOwnedSkins ownedSkins, SkinCenterModel skinCenterModel, CoinsAccessModel coinsAccessModel, IMailClaimAttachmentsStrategy claimAttachmentsStrategy, IComponentInstantiateContent<MailDialogErrorLabelView> errorLabelContent, PointerButtonsItemModel tooltipItemsModel, IRegisterDisposable disposable) { }

	private void AddError(List<IDisposableContent`1<MailDialogErrorLabelView>> errors, Transform container, LocalizedString message) { }

	private void ClearErrors(List<IDisposableContent`1<MailDialogErrorLabelView>> errors) { }

	private void ClearErrors() { }

	private void FillCurrencyErrors(bool canClaimCash, bool canClaimAttachmentsHere, bool allFit, bool coinsBlockedByBankAccount) { }

	private void FillItemsErrors(bool canClaimAttachmentsHere, bool allFit) { }

	private void Rebuild() { }

	private void RebuildCurrencyTooltips(MailModel mail) { }

	private static void RefreshCurrency(MailDialogCurrencyView currencyView, int amount, int claimedAmount) { }

	private void RefreshDynamic() { }

	private void RefreshErrors(bool canClaimCash, bool canClaimItems, bool canClaimAttachmentsHere, bool allFit, bool coinsBlockedByBankAccount) { }

	public override void Update() { }

}

