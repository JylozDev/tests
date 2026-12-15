namespace Game.Global.PopupNotificationDialog;

public class ClanInviteNotificationsUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <OnDeclineInvite>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanInviteNotificationsUpdater <>4__this; //Field offset: 0x28
		public string clanId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly PopupNotificationsModel _popupNotificationsModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly SocialModel _socialModel; //Field offset: 0x28
	private readonly IRoomConnection _regionUser; //Field offset: 0x30
	private readonly HashSet<ClanInviteSlotDescription> _toRemove; //Field offset: 0x38
	private readonly Dictionary<ClanInviteSlotDescription, Clan> _models; //Field offset: 0x40
	private bool _isProgress; //Field offset: 0x48

	public ClanInviteNotificationsUpdater(GlobalModel globalModel, IRoomConnection regionUser, INow now, IRegisterDisposable registerDisposable) { }

	private void AddNewNotifications() { }

	[AsyncStateMachine(typeof(<OnDeclineInvite>d__13))]
	private void OnDeclineInvite(string clanId) { }

	private void RemoveAllNotifications() { }

	private void RemoveNotValidNotifications() { }

	public override void Update() { }

}

