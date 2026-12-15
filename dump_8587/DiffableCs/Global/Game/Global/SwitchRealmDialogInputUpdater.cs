namespace Game.Global;

public class SwitchRealmDialogInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public SwitchRealmDialogModel switchRealmDialog; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal void <.ctor>b__0(bool isOn) { }

	}

	[CompilerGenerated]
	private struct <SearchRealm>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SwitchRealmDialogInputUpdater <>4__this; //Field offset: 0x28
		private int <realm>5__2; //Field offset: 0x30
		private RealmTypeDescription <realmType>5__3; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x18
	private readonly CommunitySelectionDialogModel _communitySelectionDialog; //Field offset: 0x20
	private readonly ModalInputFieldModel _realmInputModel; //Field offset: 0x28
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x38
	private readonly IRoomConnection _regionUserRoom; //Field offset: 0x40
	private readonly RealmsInfoModel _realmsInfo; //Field offset: 0x48
	private readonly SwitchRealmViewDescription _switchRealmViewDescription; //Field offset: 0x50
	private readonly Action _searchRealm; //Field offset: 0x58
	private readonly RegionUserExpiringResourcesModel _regionUserExpiringResourcesModel; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x68

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public SwitchRealmDialogInputUpdater(GlobalModel globalModel, SwitchRealmViewDescription switchRealmViewDescription, SwitchRealmDialogView view, CompositeButtonView closeButton, CompositeButtonView[] communitiesButtons, SwitchRealmDialogModel switchRealmDialog, CommunitySelectionDialogModel communitySelectionDialog, ModalInputFieldModel realmIdInputModel, InputActions actions, GlobalUISoundModel soundModel, IRoomConnection regionUserRoom, ClickableItemsModel<RealmEntry> realmEntries, ClickableItemsModel<RealmEntry> toolTipRealmEntries, PointerItemsModel<SteamFriend> friendTooltipItems, PointerItemsModel<List`1<SteamFriend>> moreFriendsTooltipItems, RealmsInfoModel realmsInfo, RegionUserExpiringResourcesModel regionUserExpiringResourcesModel, NetworkStatusModel networkStatusModel, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnRealmEntryClicked(RealmEntry entry) { }

	private void OnRefreshButtonClicked() { }

	private void OnSearchButtonClicked() { }

	private void OnSwitchRealmConfirmClicked() { }

	private void OpenCommunitySelection() { }

	[AsyncStateMachine(typeof(<SearchRealm>d__15))]
	private void SearchRealm() { }

}

