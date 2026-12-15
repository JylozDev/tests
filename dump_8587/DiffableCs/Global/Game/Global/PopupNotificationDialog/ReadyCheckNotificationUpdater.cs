namespace Game.Global.PopupNotificationDialog;

public class ReadyCheckNotificationUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ReadyCheckNotificationUpdater <>4__this; //Field offset: 0x28
		public PartyReadyCheckStatusDescription status; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private class ReadyCheckNotificationFingerprint : IEquatable<ReadyCheckNotificationFingerprint>
	{
		[CompilerGenerated]
		private readonly long <EndTs>k__BackingField; //Field offset: 0x10

		public long EndTs
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public ReadyCheckNotificationFingerprint(long EndTs) { }

		[CompilerGenerated]
		protected ReadyCheckNotificationFingerprint(ReadyCheckNotificationFingerprint original) { }

		[CompilerGenerated]
		public override ReadyCheckNotificationFingerprint <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long EndTs) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ReadyCheckNotificationFingerprint other) { }

		[CompilerGenerated]
		public long get_EndTs() { }

		[CompilerGenerated]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ReadyCheckNotificationFingerprint left, ReadyCheckNotificationFingerprint right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ReadyCheckNotificationFingerprint left, ReadyCheckNotificationFingerprint right) { }

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EndTs(long value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PopupNotificationsModel _notificationsModel; //Field offset: 0x18
	private readonly PopupNotificationKeys _popupNotificationKeys; //Field offset: 0x20
	private readonly IRoomConnection _roomConnection; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x38
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x40
	private readonly IDelayedResponsesModel _delayedResponsesModel; //Field offset: 0x48
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x50
	private readonly SocialModel _socialModel; //Field offset: 0x58
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x60
	private readonly Text<LocalizedString, String> _settlementDefaultName; //Field offset: 0x68
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x70
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x78
	private readonly Text _hiddenInfoLabel; //Field offset: 0x80
	private readonly LocationConnectionLimitNotifier _connectionLimitNotifier; //Field offset: 0x88
	private ReadyCheckNotificationFingerprint _fingerprint; //Field offset: 0x90
	private Default _model; //Field offset: 0x98
	private bool _isProgress; //Field offset: 0xA0

	public ReadyCheckNotificationUpdater(GlobalModel globalModel, PopupNotificationKeys popupNotificationKeys, IRoomConnection roomConnection, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__20_0() { }

	private string GetLocationShortName() { }

	private void OnDecline() { }

	private void OnReady() { }

	private void RemoveNotification() { }

	[AsyncStateMachine(typeof(<SendMessage>d__28))]
	private void SendMessage(PartyReadyCheckStatusDescription status) { }

	private void TryAddNotification() { }

	private void TryRemoveNotification() { }

	public override void Update() { }

}

