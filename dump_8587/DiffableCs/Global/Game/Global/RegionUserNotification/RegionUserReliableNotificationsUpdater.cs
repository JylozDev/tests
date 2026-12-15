namespace Game.Global.RegionUserNotification;

public class RegionUserReliableNotificationsUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendAck>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RegionUserReliableNotificationsUpdater <>4__this; //Field offset: 0x28
		public ReliableNotificationDescription notification; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ReliableNotificationsModel _reliableNotificationsModel; //Field offset: 0x10
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x18
	private readonly SystemChatMessageSource _systemChat; //Field offset: 0x20
	private readonly ClanModel _clanModel; //Field offset: 0x28
	private readonly IRoomConnection _regionUserConnection; //Field offset: 0x30
	private readonly RegionUserNotificationsLocalization _localization; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly Boolean[] _ackProcessing; //Field offset: 0x48
	private long _resetFlagsAt; //Field offset: 0x50
	private bool _needClearProcessingFlags; //Field offset: 0x58

	public RegionUserReliableNotificationsUpdater(GlobalModel globalModel, INow now, IRoomConnection regionUserConnection, RegionUserNotificationsLocalization localization) { }

	private void NotifyClanJoinedWithChat() { }

	private void NotifyWithChat(ReliableNotificationDescription notification) { }

	private void ProcessNotificationInRuntime(ReliableNotificationDescription notification) { }

	[AsyncStateMachine(typeof(<SendAck>d__13))]
	private void SendAck(ReliableNotificationDescription notification) { }

	private void TryProcessNotifications(bool startupOnlyChat) { }

	public override void Update() { }

}

