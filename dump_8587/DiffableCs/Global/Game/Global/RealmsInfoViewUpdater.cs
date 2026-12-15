namespace Game.Global;

public class RealmsInfoViewUpdater : IUpdater
{
	[IsReadOnly]
	private struct RealmEntryBinding
	{
		public readonly RealmEntry Entry; //Field offset: 0x0
		public readonly List<IUpdater> Updaters; //Field offset: 0x8
		public readonly IRegisterDisposable Disposable; //Field offset: 0x10

		public RealmEntryBinding(RealmEntry entry, List<IUpdater> updaters, IRegisterDisposable disposable) { }

	}

	private readonly RealmsInfoModel _realmsInfoModel; //Field offset: 0x10
	private readonly string _region; //Field offset: 0x18
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x20
	private readonly ClickableItemsModel<RealmEntry> _realmEntriesClickableItems; //Field offset: 0x28
	private readonly ClickableItemsModel<RealmEntry> _toolTipRealmEntriesClickableItems; //Field offset: 0x30
	private readonly PointerItemsModel<SteamFriend> _friendTooltipItems; //Field offset: 0x38
	private readonly PointerItemsModel<List`1<SteamFriend>> _moreFriendsTooltipItems; //Field offset: 0x40
	private readonly SwitchRealmDialogView _dialogView; //Field offset: 0x48
	private readonly Dictionary<RealmEntryView, RealmEntryBinding> _bindings; //Field offset: 0x50
	private readonly VerticalSliceScrollViewUpdater<RealmEntryView, RealmEntry> _sliceScrollViewUpdater; //Field offset: 0x58
	private readonly INow _now; //Field offset: 0x60
	private readonly RealmNamesViewDescription _realmNamesViewDescription; //Field offset: 0x68
	private readonly SwitchRealmViewDescription _switchRealmViewDescription; //Field offset: 0x70
	private readonly GlobalModel _globalModel; //Field offset: 0x78
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x80
	private readonly UpdaterPool _updaterPool; //Field offset: 0x88
	private readonly List<RealmEntry> _dataCache; //Field offset: 0x90
	private RealmEntry _recommendedRealm; //Field offset: 0x98
	private readonly Comparison<RealmEntry> _realmsComparison; //Field offset: 0xA0
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0xA8
	private long _sortedCacheUpdateTs; //Field offset: 0xB0
	private int _friendsVersion; //Field offset: 0xB8
	private bool _isFriendsOnly; //Field offset: 0xBC
	private bool _shouldHideInfo; //Field offset: 0xBD
	private RealmTypeDescription _realmType; //Field offset: 0xC0

	public RealmsInfoViewUpdater(RealmsInfoModel realmsInfoModel, SwitchRealmDialogModel switchRealmDialog, ClickableItemsModel<RealmEntry> realmEntriesClickableItems, ClickableItemsModel<RealmEntry> toolTipRealmEntriesClickableItems, PointerItemsModel<SteamFriend> friendTooltipItems, PointerItemsModel<List`1<SteamFriend>> moreFriendsTooltipItems, SwitchRealmDialogView dialogView, IComponentInstantiateContent<RealmEntryView> realmEntryTemplate, IRegisterDisposable disposable, INow now, SwitchRealmViewDescription switchRealmViewDescription, GlobalModel globalModel, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool) { }

	private RealmEntryBinding Bind(RealmEntryView view, RealmEntry entry, List<IUpdater> updaters) { }

	private void CalculateRecommendedRealm() { }

	private void ClearEntryView(RealmEntryView view) { }

	private void ClearViews() { }

	private int CompareRealms(RealmEntry left, RealmEntry right) { }

	private void DisposeBindings() { }

	private bool HasRealmFriends(RealmEntry realm) { }

	private bool IsSearchResultCached() { }

	private void RemoveRealmsWithoutFriends() { }

	private void SelectRealm(RealmEntry previousSelected) { }

	private void StretchCellToViewportWidth() { }

	public override void Update() { }

	private bool UpdateCache() { }

	private void UpdateEntryView(RealmEntryView view, RealmEntry entry) { }

	private void UpdateRealmListState() { }

	private void UpdateStreamerSensitiveInfo() { }

}

