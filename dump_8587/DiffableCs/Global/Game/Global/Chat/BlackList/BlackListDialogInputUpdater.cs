namespace Game.Global.Chat.BlackList;

public class BlackListDialogInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private struct <OnRemoveFromBlackListClicked>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BlackListDialogInputUpdater <>4__this; //Field offset: 0x28
		public long publicId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly BlackListDialogModel _dialogModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly IRoomConnection _userRoom; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x30
	private bool _isRequesting; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x40

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public BlackListDialogInputUpdater(BlackListDialogView view, GlobalModel globalModel, GlobalScreenContent content, InputActions actions, ClickableItemsModel<Int64> publicIds, IRoomConnections roomConnections) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClose() { }

	[AsyncStateMachine(typeof(<OnRemoveFromBlackListClicked>d__8))]
	private void OnRemoveFromBlackListClicked(long publicId) { }

}

