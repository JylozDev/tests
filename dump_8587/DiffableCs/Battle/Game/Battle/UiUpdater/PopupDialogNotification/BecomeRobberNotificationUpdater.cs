namespace Game.Battle.UiUpdater.PopupDialogNotification;

public class BecomeRobberNotificationUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BecomeRobberNotificationUpdater <>4__this; //Field offset: 0x28
		public PartyReadyCheckStatusDescription status; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private class BecomeRobberFingerprint : IEquatable<BecomeRobberFingerprint>
	{
		[CompilerGenerated]
		private readonly long <EntityId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly long <EndTs>k__BackingField; //Field offset: 0x18

		public long EndTs
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public long EntityId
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

		public BecomeRobberFingerprint(long EntityId, long EndTs) { }

		[CompilerGenerated]
		protected BecomeRobberFingerprint(BecomeRobberFingerprint original) { }

		[CompilerGenerated]
		public override BecomeRobberFingerprint <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long EntityId, out long EndTs) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BecomeRobberFingerprint other) { }

		[CompilerGenerated]
		public long get_EndTs() { }

		[CompilerGenerated]
		public long get_EntityId() { }

		[CompilerGenerated]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BecomeRobberFingerprint left, BecomeRobberFingerprint right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BecomeRobberFingerprint left, BecomeRobberFingerprint right) { }

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EndTs(long value) { }

		[CompilerGenerated]
		public void set_EntityId(long value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PopupNotificationsModel _popupNotificationsModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotification; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly PopupNotificationKeys _popupNotificationKeys; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableTargetActionsKeys; //Field offset: 0x40
	private readonly IRoomConnection _roomConnection; //Field offset: 0x48
	private readonly SocialModel _socialModel; //Field offset: 0x50
	private BecomeRobberFingerprint _fingerprint; //Field offset: 0x58
	private Default _model; //Field offset: 0x60
	private bool _isAutoApplied; //Field offset: 0x68
	private bool _isProgress; //Field offset: 0x69

	public BecomeRobberNotificationUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, INow now, LocalizationKeys localizationKeys, IRoomConnection roomConnection, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private bool <TryAddNotification>b__19_0(PartyMemberModel m) { }

	private void Dispose() { }

	private void OnAccept() { }

	private void OnDecline() { }

	private void RemoveNotification() { }

	[AsyncStateMachine(typeof(<SendMessage>d__23))]
	private void SendMessage(PartyReadyCheckStatusDescription status) { }

	private bool TryAccept() { }

	private void TryAddNotification() { }

	private void TryRemoveNotification() { }

	public override void Update() { }

}

