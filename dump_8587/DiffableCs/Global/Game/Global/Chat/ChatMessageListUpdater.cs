namespace Game.Global.Chat;

public class ChatMessageListUpdater : IUpdater
{
	private readonly ChatChannelModel _channelModel; //Field offset: 0x10
	private readonly ChatDialogView _dialogView; //Field offset: 0x18
	private readonly IComponentInstantiateContent<ChatMessageView> _template; //Field offset: 0x20
	private readonly ChatViewDescription _chatViewDescription; //Field offset: 0x28
	private readonly ClickableItemsModel<ChatMessagePair> _clickableMessages; //Field offset: 0x30
	private readonly Dictionary<ChatMessageModel, ChatMessagePair> _visibleMessages; //Field offset: 0x38
	private readonly Queue<ChatMessageModel> _scrollMessages; //Field offset: 0x40
	private readonly ChatMessageBuildRules _chatMessageBuildRules; //Field offset: 0x48
	private bool _isRebuildPending; //Field offset: 0x50

	public ChatMessageListUpdater(GlobalModel globalModel, ChatChannelModel channelModel, ChatDialogView dialogView, IComponentInstantiateContent<ChatMessageView> template, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions, ClickableItemsModel<ChatMessagePair> clickableMessages, IRegisterDisposable disposable) { }

	private void Build(ChatMessageModel message, out RectTransform rect) { }

	private void ClearScroll() { }

	private void Destroy(ChatMessageModel model) { }

	private void HoldInScroll(ChatMessageModel message) { }

	private void InitScroll() { }

	private void PrintMessage(ChatMessageModel message) { }

	public override void Update() { }

}

