namespace Game.Global.Mail.Updaters;

public class MailDialogSelectedMailItemsUpdater : IUpdater
{
	private readonly MailboxModel _mailboxModel; //Field offset: 0x10
	private readonly MailDialogModel _dialogModel; //Field offset: 0x18
	private readonly MailDialogView _view; //Field offset: 0x20
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly MailViewDescriptions _mailViewDescriptions; //Field offset: 0x38
	private readonly IComponentInstantiateContent<MailDialogItemView> _itemContent; //Field offset: 0x40
	private readonly PointerButtonsItemModel _tooltipItemsModel; //Field offset: 0x48
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"content", "context", "count"})]
	private readonly List<ValueTuple`3<IDisposableContent`1<MailDialogItemView>, MailItemContext, Int32>> _items; //Field offset: 0x50
	private readonly List<MailItemContext> _contextsBuffer; //Field offset: 0x58
	private int _shownMailId; //Field offset: 0x60

	public MailDialogSelectedMailItemsUpdater(MailboxModel mailboxModel, MailDialogModel dialogModel, MailDialogView view, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<MailDialogItemView> itemContent, PointerButtonsItemModel tooltipItemsModel, IRegisterDisposable disposable) { }

	private void ClearItems() { }

	private static int GetDisplayedAmount(Item item) { }

	private void Rebuild() { }

	private void RefreshCount(int index) { }

	private void RefreshDynamic() { }

	public override void Update() { }

}

