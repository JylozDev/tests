namespace Game.Global.Party.Dialog;

public class PartyManagerInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public int lineIndex; //Field offset: 0x10
		public PartyManagerInputUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private struct <OnKickPlayerButtonClick>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PartyManagerInputUpdater <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLeaveButtonClick>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PartyManagerInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnMakeLeaderButtonClick>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PartyManagerInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PartyManagerDialogModel _partyManagerDialogModel; //Field offset: 0x18
	private readonly PartyManagerDialogView _partyManagerDialogView; //Field offset: 0x20
	private readonly IRoomConnection _roomConnectionsRegionUser; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x40
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x48
	private readonly IDelayedResponsesModel _delayedResponsesModel; //Field offset: 0x50
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x58
	private readonly PrivateChatContext _privateChatContext; //Field offset: 0x60
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x68
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x78

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public PartyManagerInputUpdater(PartyManagerDialogModel partyManagerDialogModel, InputActions inputAction, PartyManagerDialogView partyManagerDialogView, ClickButtonView clickButtonView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, GlobalModel globalModel, ChatDialogModel chatDialogModel, ChatLocalization chatLocalization) { }

	private void Close() { }

	private bool ContainMember(long publicId) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void Notify(LocalizedString localizedString) { }

	private void OnAddToBlackListClick() { }

	private void OnContextButtonClick(int index) { }

	private void OnInvitePlayerButtonClick() { }

	[AsyncStateMachine(typeof(<OnKickPlayerButtonClick>d__22))]
	private void OnKickPlayerButtonClick() { }

	[AsyncStateMachine(typeof(<OnLeaveButtonClick>d__23))]
	private void OnLeaveButtonClick() { }

	[AsyncStateMachine(typeof(<OnMakeLeaderButtonClick>d__20))]
	private void OnMakeLeaderButtonClick() { }

	private void OnRemoveFromBlackListClick() { }

	private void OnWhisperClick() { }

	private void ParseChangeLeaderResponse(string value) { }

}

