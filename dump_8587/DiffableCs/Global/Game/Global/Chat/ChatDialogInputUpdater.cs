namespace Game.Global.Chat;

public class ChatDialogInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private struct <TrySendChatMessage>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public string chatMessage; //Field offset: 0x28
		public ChatDialogInputUpdater <>4__this; //Field offset: 0x30
		public RoomInput roomInput; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _previousTab = -1; //Field offset: 0x0
	private const int _nextTab = 1; //Field offset: 0x0
	private const string _forbiddenInput = "^(?:\s*<\/?noparse>\s*)*$|^\s*$"; //Field offset: 0x0
	private readonly ChatDialogModel _chatDialog; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly ChatDialogView _view; //Field offset: 0x20
	private readonly InputActions _inputActions; //Field offset: 0x28
	private readonly ChatLocalization _localization; //Field offset: 0x30
	private readonly List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> _tabViews; //Field offset: 0x38
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private readonly PrivateChatChannelsModel _privateChatChannelsModel; //Field offset: 0x48
	private readonly INow _userNow; //Field offset: 0x50
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x58
	private readonly SystemChatMessageSource _predictedPrivateChatInput; //Field offset: 0x60
	private readonly BlackListModel _blackListModel; //Field offset: 0x68
	private readonly BadWordsFilterModel _badWordsFilter; //Field offset: 0x70
	private readonly ChatDialogHandleHyperlinksInputRules _hyperlinksInputRules; //Field offset: 0x78
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x80
	private readonly GlobalLocalizationKeys _globalLocalization; //Field offset: 0x88
	private bool _isMessageClicked; //Field offset: 0x90
	private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler; //Field offset: 0x98
	private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler; //Field offset: 0xA0

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 48
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ChatDialogInputUpdater(GlobalModel globalModel, ChatDialogModel chatDialog, ChatDialogView view, InputActions inputActions, ClickableItemsModel<ChatTab> clickableTabs, ChatViewDescription chatViewDescription, List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> tabViews, ClickableItemsModel<PrivateChannel> privateChannels, ClickableItemsModel<ChatMessagePair> messages, ClickableItemsModel<ContextAction> contextActions, GeneralContextActionRules contextActionRules, GlobalScreenContent globalScreenContent) { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private int GetIndexOfTab(ChatTab tab) { }

	private void Notify(IText text) { }

	private void OnBackToPrivatesList() { }

	private void OnChatClose() { }

	private void OnChatSubmit() { }

	private void OnChatTabClicked(ChatTab tab) { }

	private void OnContextActionClicked(ContextAction contextAction) { }

	private void OnMessageClicked(ChatMessagePair message) { }

	private void OnPrivateChannelClicked(PrivateChannel privateChannel) { }

	private void OnTabulationHotkeyClicked() { }

	private void OnTouchChatSubmit() { }

	private void SwitchToTab(int tabDirection) { }

	[AsyncStateMachine(typeof(<TrySendChatMessage>d__26))]
	private void TrySendChatMessage(string chatMessage, RoomInput roomInput) { }

	private void TryToCloseContextOnClickElsewhere() { }

}

