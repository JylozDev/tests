namespace Game.Global.PopupNotificationDialog;

public class PartyInviteNotificationsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public InviteNotificationFingerprint fingerprint; //Field offset: 0x10
		public PartyInviteNotificationsUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <AddNewNotifications>b__0() { }

		internal void <AddNewNotifications>b__1() { }

	}

	[CompilerGenerated]
	private struct <OnAcceptInvite>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PartyInviteNotificationsUpdater <>4__this; //Field offset: 0x28
		public string partyId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnDeclineInvite>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PartyInviteNotificationsUpdater <>4__this; //Field offset: 0x28
		public string partyId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class InviteNotificationFingerprint : IEquatable<InviteNotificationFingerprint>
	{
		[CompilerGenerated]
		private readonly PartyIncomingInviteModel <InviteModel>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly long <EndTs>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly string <PartyId>k__BackingField; //Field offset: 0x28

		public long EndTs
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public PartyIncomingInviteModel InviteModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string PartyId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public InviteNotificationFingerprint(PartyIncomingInviteModel InviteModel, long PublicId, long EndTs, string PartyId) { }

		[CompilerGenerated]
		protected InviteNotificationFingerprint(InviteNotificationFingerprint original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public override InviteNotificationFingerprint <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out PartyIncomingInviteModel InviteModel, out long PublicId, out long EndTs, out string PartyId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(InviteNotificationFingerprint other) { }

		[CompilerGenerated]
		public long get_EndTs() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public PartyIncomingInviteModel get_InviteModel() { }

		[CompilerGenerated]
		public string get_PartyId() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(InviteNotificationFingerprint left, InviteNotificationFingerprint right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(InviteNotificationFingerprint left, InviteNotificationFingerprint right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EndTs(long value) { }

		[CompilerGenerated]
		public void set_InviteModel(PartyIncomingInviteModel value) { }

		[CompilerGenerated]
		public void set_PartyId(string value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PopupNotificationsModel _popupNotificationsModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly PopupNotificationKeys _popupNotificationKeys; //Field offset: 0x28
	private readonly IRoomConnection _regionUser; //Field offset: 0x30
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x38
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private readonly IDelayedResponsesModel _delayedResponsesModel; //Field offset: 0x48
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x50
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x58
	private readonly HashSet<InviteNotificationFingerprint> _toRemove; //Field offset: 0x60
	private readonly Dictionary<InviteNotificationFingerprint, PopupNotification> _models; //Field offset: 0x68
	private readonly SocialModel _socialModel; //Field offset: 0x70
	private bool _isProgress; //Field offset: 0x78

	public PartyInviteNotificationsUpdater(GlobalModel globalModel, INow now, PopupNotificationKeys popupNotificationKeys, IRoomConnection regionUser, IRegisterDisposable registerDisposable, PartyLocalization partyLocalization) { }

	private void AddNewNotifications() { }

	private void Notify(LocalizedString localizedString) { }

	[AsyncStateMachine(typeof(<OnAcceptInvite>d__21))]
	private void OnAcceptInvite(string partyId) { }

	[AsyncStateMachine(typeof(<OnDeclineInvite>d__20))]
	private void OnDeclineInvite(string partyId) { }

	private void ParseResponse(string value) { }

	private void RemoveAllNotifications() { }

	private void RemoveNotValidNotifications() { }

	public override void Update() { }

}

