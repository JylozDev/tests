namespace Game.Global;

public class SearchRealmsInSelectedRegionUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <RefreshRegionRealms>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SearchRealmsInSelectedRegionUpdater <>4__this; //Field offset: 0x28
		public RealmTypeDescription realmType; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private RegionRealmsListItem[] _resultContainer; //Field offset: 0x10
	private readonly RealmsInfoModel _realmsInfoModel; //Field offset: 0x18
	private readonly string _region; //Field offset: 0x20
	private readonly RegionUserExpiringResourcesModel _expiringResources; //Field offset: 0x28
	private readonly IRoomConnection _regionUserRoomConnection; //Field offset: 0x30
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x38
	private readonly PersonalNotificationModel _personalNotification; //Field offset: 0x40
	private readonly SwitchRealmLocalization _switchRealmLocalization; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private bool _isRequesting; //Field offset: 0x58

	public SearchRealmsInSelectedRegionUpdater(GlobalModel globalModel, IRoomConnection regionUserRoomConnection, SwitchRealmDialogModel switchRealmDialog, SwitchRealmLocalization switchRealmLocalization, INow now) { }

	[AsyncStateMachine(typeof(<RefreshRegionRealms>d__12))]
	private void RefreshRegionRealms(RealmTypeDescription realmType) { }

	public override void Update() { }

}

