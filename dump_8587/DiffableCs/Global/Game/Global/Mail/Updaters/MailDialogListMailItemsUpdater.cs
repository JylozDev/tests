namespace Game.Global.Mail.Updaters;

public class MailDialogListMailItemsUpdater : UpdaterPoolItem, IUpdater
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"content", "context"})]
	private readonly List<ValueTuple`2<IDisposableContent`1<MailDialogItemView>, MailItemContext>> _items; //Field offset: 0x20
	private readonly List<Int32> _unclaimedIndices; //Field offset: 0x28
	private readonly List<MailItemContext> _allContexts; //Field offset: 0x30
	private MailDialogListItemView _listItemView; //Field offset: 0x38
	private SkinCenterModel _skinCenterModel; //Field offset: 0x40
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x48
	private MailViewDescriptions _mailViewDescriptions; //Field offset: 0x50
	private IComponentInstantiateContent<MailDialogItemView> _itemContent; //Field offset: 0x58
	private IComponentInstantiateContent<MailDialogMoreItemsView> _moreItemsContent; //Field offset: 0x60
	private ulong _claimedMask; //Field offset: 0x68
	private IDisposableContent<MailDialogMoreItemsView> _moreItems; //Field offset: 0x70

	public MailDialogListMailItemsUpdater() { }

	private int CalculateVisibleCount(List<Int32> unclaimedIndices) { }

	private void ClearViews() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MailDialogListMailItemsUpdater Init(MailModel mail, MailDialogListItemView listItemView, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<MailDialogItemView> itemContent, IComponentInstantiateContent<MailDialogMoreItemsView> moreItemsContent) { }

	protected virtual void OnUpdate() { }

	private void RefreshIcons() { }

	private void Render() { }

}

