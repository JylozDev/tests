namespace Game.Global.Mail.Updaters;

public class MailDialogListMailsViewUpdater : IUpdater
{
	private struct MailComparer : IComparer<Int32>
	{
		public MailboxModel MailboxModel; //Field offset: 0x0

		public override int Compare(int a, int b) { }

	}

	private readonly MailboxModel _mailboxModel; //Field offset: 0x10
	private readonly MailDialogModel _dialogModel; //Field offset: 0x18
	private readonly MailDialogView _dialogView; //Field offset: 0x20
	private readonly ClickableItemsModel<Int32> _clickableItemsModel; //Field offset: 0x28
	private readonly IComponentInstantiateContent<MailDialogListItemView> _listItemContent; //Field offset: 0x30
	private readonly IComponentInstantiateContent<MailDialogItemView> _itemContent; //Field offset: 0x38
	private readonly IComponentInstantiateContent<MailDialogMoreItemsView> _moreItemsContent; //Field offset: 0x40
	private readonly IComponentInstantiateContent<LogDateView> _dateContent; //Field offset: 0x48
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x50
	private readonly MailAttachmentOwnedSkins _ownedSkins; //Field offset: 0x58
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x60
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x68
	private readonly INow _now; //Field offset: 0x70
	private readonly UpdaterPool _updaterPool; //Field offset: 0x78
	private readonly DateTime _nowDate; //Field offset: 0x80
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"content", "updaters", "disposable"})]
	private readonly Dictionary<Int32, ValueTuple`3<IDisposableContent`1<MailDialogListItemView>, List`1<IUpdater>, IRegisterDisposable>> _items; //Field offset: 0x88
	private readonly List<IDisposableContent`1<LogDateView>> _dateHeaders; //Field offset: 0x90
	private readonly List<Int32> _removeBuffer; //Field offset: 0x98
	private readonly List<Int32> _sortBuffer; //Field offset: 0xA0
	private readonly MailComparer _mailComparer; //Field offset: 0xA8
	private bool _needSync; //Field offset: 0xB0

	public MailDialogListMailsViewUpdater(MailboxModel mailboxModel, MailDialogModel dialogModel, MailDialogView dialogView, ClickableItemsModel<Int32> clickableItemsModel, IComponentInstantiateContent<MailDialogListItemView> listItemContent, IComponentInstantiateContent<MailDialogItemView> itemContent, IComponentInstantiateContent<MailDialogMoreItemsView> moreItemsContent, IComponentInstantiateContent<LogDateView> dateContent, SkinCenterModel skinCenterModel, MailAttachmentOwnedSkins ownedSkins, GlobalScreenContent globalScreenContent, RegionUserModel regionUserModel, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void AddMissingViews() { }

	private void Clear() { }

	private void ClearDateHeaders() { }

	private MailListState GetListState() { }

	private void RemoveStaleViews() { }

	private void SortItemViews() { }

	private void TryRefillViews() { }

	public override void Update() { }

}

