namespace Game.Global.Chat;

public class MiniChatMessageListUpdater : IUpdater
{
	private readonly ChatDialogModel _chatDialog; //Field offset: 0x10
	private readonly MiniChatView _view; //Field offset: 0x18
	private readonly IComponentInstantiateContent<ChatMessageView> _template; //Field offset: 0x20
	private readonly ChatViewDescription _chatViewDescription; //Field offset: 0x28
	private ChatChannelModel _wasSelected; //Field offset: 0x30
	private readonly List<ChatMessageModel> _container; //Field offset: 0x38
	private readonly SlidingList<IDisposableContent`1<ChatMessageView>> _drawnMessages; //Field offset: 0x40
	private readonly ChatMessageBuildRules _chatMessageBuildRules; //Field offset: 0x48
	private readonly int _capacity; //Field offset: 0x50
	private bool _wasVisible; //Field offset: 0x54

	public MiniChatMessageListUpdater(GlobalModel globalModel, ChatDialogModel chatDialog, MiniChatView view, IComponentInstantiateContent<ChatMessageView> template, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions, IRegisterDisposable disposable) { }

	private void Clear() { }

	private IDisposableContent<ChatMessageView> PrintMessage(ChatMessageModel message) { }

	private void Relocate() { }

	private void SetupNew() { }

	public override void Update() { }

}

