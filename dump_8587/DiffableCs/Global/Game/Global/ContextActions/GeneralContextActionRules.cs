namespace Game.Global.ContextActions;

public class GeneralContextActionRules
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ReportReasonViewDescription, LocalizedString> <>9__38_0; //Field offset: 0x8
		public static Func<ReportReasonViewDescription, ReportReasonDescription> <>9__38_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal LocalizedString <.ctor>b__38_0(ReportReasonViewDescription v) { }

		internal ReportReasonDescription <.ctor>b__38_1(ReportReasonViewDescription v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public GeneralContextActionRules <>4__this; //Field offset: 0x10
		public long publicId; //Field offset: 0x18
		public Action <>9__0; //Field offset: 0x20

		public <>c__DisplayClass44_0() { }

		internal void <KickUserFromParty>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public GeneralContextActionRules <>4__this; //Field offset: 0x10
		public IRoomConnection roomConnection; //Field offset: 0x18
		public long publicId; //Field offset: 0x20
		public ModalRadioGroupSelectionModel model; //Field offset: 0x28

		public <>c__DisplayClass50_0() { }

		internal void <TrySendReport>b__0() { }

		internal bool <TrySendReport>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		public GeneralContextActionRules <>4__this; //Field offset: 0x10
		public SectorDescription sector; //Field offset: 0x18
		public SettlementDescription settlement; //Field offset: 0x20
		public ModalRadioGroupSelectionModel model; //Field offset: 0x28

		public <>c__DisplayClass52_0() { }

		internal void <TrySendSettlementNameReport>b__0() { }

		internal bool <TrySendSettlementNameReport>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public GeneralContextActionRules <>4__this; //Field offset: 0x10
		public long publicId; //Field offset: 0x18

		public <>c__DisplayClass55_0() { }

		internal void <KickFromClan>b__0() { }

	}

	[CompilerGenerated]
	private struct <AddToBlackList>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GeneralContextActionRules <>4__this; //Field offset: 0x28
		public long publicId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InviteToClan>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GeneralContextActionRules <>4__this; //Field offset: 0x28
		public long publicId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnKickConfirm>d__57 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GeneralContextActionRules <>4__this; //Field offset: 0x28
		public long publicId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnKickFromPartyConfirm>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GeneralContextActionRules <>4__this; //Field offset: 0x28
		public long publicId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnSendMessage>d__51 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GeneralContextActionRules <>4__this; //Field offset: 0x28
		public IRoomConnection roomConnection; //Field offset: 0x30
		public long publicId; //Field offset: 0x38
		public ReportReasonDescription reason; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnSendSettlementNameReport>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GeneralContextActionRules <>4__this; //Field offset: 0x28
		public SectorDescription sector; //Field offset: 0x30
		public SettlementDescription settlement; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoveUserFromBlackList>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GeneralContextActionRules <>4__this; //Field offset: 0x28
		public long publicId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ChatDialogModel _chatDialog; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly IUpdater _updater; //Field offset: 0x20
	private readonly ChatViewDescription _chatViewDescription; //Field offset: 0x28
	private readonly IRoomConnections _roomConnections; //Field offset: 0x30
	private readonly InputActions _inputActions; //Field offset: 0x38
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private readonly PrivateChatChannelsModel _privateChatChannelsModel; //Field offset: 0x48
	private readonly SystemChatMessageSource _predictedPrivateChatInput; //Field offset: 0x50
	private readonly PrivateChatContext _privateChatContext; //Field offset: 0x58
	private readonly InviteToPartyIntentionModel _inviteIntention; //Field offset: 0x60
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x68
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x70
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x78
	private readonly ContextLocalization _contextLocalization; //Field offset: 0x80
	private readonly PartyModel _partyModel; //Field offset: 0x88
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x90
	private readonly IRoomConnection _regionUserRoom; //Field offset: 0x98
	private readonly IRoomConnection _userRoom; //Field offset: 0xA0
	private readonly GlobalLocalizationKeys _globalLocalization; //Field offset: 0xA8
	private readonly IDelayedResponsesModel _delayedResponsesModel; //Field offset: 0xB0
	private readonly BlackListModel _blackListModel; //Field offset: 0xB8
	private readonly ChatLocalization _chatLocalization; //Field offset: 0xC0
	private readonly ReportReasonViewDescriptions _reportReasonViewDescriptions; //Field offset: 0xC8
	private readonly LocalizedString[] _reportReasonsLabels; //Field offset: 0xD0
	private readonly ReportReasonDescription[] _reportReasonsDescriptions; //Field offset: 0xD8
	private readonly LocalizedString[] _settlementNameReportReasonsLabels; //Field offset: 0xE0
	private readonly RegionUserModel _regionUserModel; //Field offset: 0xE8
	private readonly ClanModel _clanModel; //Field offset: 0xF0
	private readonly SystemChatMessageSource _systemChat; //Field offset: 0xF8
	private readonly ISetNow _now; //Field offset: 0x100
	private TaskCompletionSource<Unit> _kickFromClan; //Field offset: 0x108
	private bool _isKickFromPartyRequesting; //Field offset: 0x110
	private bool _isAddUserInBlacklistRequesting; //Field offset: 0x111
	private bool _isRemoveUserFromBlacklistRequesting; //Field offset: 0x112
	private bool _isInviteClanRequesting; //Field offset: 0x113
	private bool _isSendReportRequesting; //Field offset: 0x114
	private bool _isKickClanRequesting; //Field offset: 0x115

	public GeneralContextActionRules(GlobalModel globalModel, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, InputActions inputActions) { }

	[AsyncStateMachine(typeof(<AddToBlackList>d__41))]
	public void AddToBlackList(long publicId) { }

	public void AddToOrRemoveFromBlackList(long publicId) { }

	public bool CanKickFromClan(long publicId) { }

	[AsyncStateMachine(typeof(<InviteToClan>d__49))]
	public void InviteToClan(long publicId) { }

	public bool IsReportAvailableByExpiringResource(out long cooldownEndTs) { }

	public void KickFromClan(long publicId, string nickname) { }

	public Task KickUserFromParty(long publicId) { }

	private void OnClosedModalDialog() { }

	[AsyncStateMachine(typeof(<OnKickConfirm>d__57))]
	private void OnKickConfirm(long publicId) { }

	private bool OnKickFromPartyCanConfirm() { }

	[AsyncStateMachine(typeof(<OnKickFromPartyConfirm>d__46))]
	private void OnKickFromPartyConfirm(long publicId) { }

	[AsyncStateMachine(typeof(<OnSendMessage>d__51))]
	private void OnSendMessage(IRoomConnection roomConnection, long publicId, ReportReasonDescription reason) { }

	[AsyncStateMachine(typeof(<OnSendSettlementNameReport>d__53))]
	private void OnSendSettlementNameReport(SectorDescription sector, SettlementDescription settlement) { }

	public void OpenPrivateChatWith(long publicId, string nickname) { }

	private void ParseKickResponse(string value) { }

	[AsyncStateMachine(typeof(<RemoveUserFromBlackList>d__42))]
	public void RemoveUserFromBlackList(long publicId) { }

	public void SendInviteToParty(long publicId) { }

	public bool TrySendReport(IRoomConnection roomConnection, long publicId, string nickname) { }

	public void TrySendSettlementNameReport(SectorDescription sector, SettlementDescription settlement, string settlementName) { }

}

