namespace Game.Global.Chat;

public class ChatRebuildMessageListByTabUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ChatDialogModel _chatDialog; //Field offset: 0x18
	private readonly ChatDialogView _view; //Field offset: 0x20
	private readonly IComponentInstantiateContent<ChatMessageView> _messageTemplate; //Field offset: 0x28
	private readonly IComponentInstantiateContent<PrivateChatContactView> _contactTemplate; //Field offset: 0x30
	private readonly ChatViewDescription _chatViewDescription; //Field offset: 0x38
	private readonly UserColorViewDescriptions _userColorViewDescriptions; //Field offset: 0x40
	private readonly ClickableItemsModel<PrivateChannel> _privatesClickableItems; //Field offset: 0x48
	private readonly ClickableItemsModel<ChatMessagePair> _clickableMessages; //Field offset: 0x50
	private ChatTab _oldTab; //Field offset: 0x58
	private IUpdater _updater; //Field offset: 0x60
	private IRegisterDisposable _disposable; //Field offset: 0x68

	public ChatRebuildMessageListByTabUpdater(GlobalModel globalModel, ChatDialogModel chatDialog, ChatDialogView view, IComponentInstantiateContent<ChatMessageView> messageTemplate, IComponentInstantiateContent<PrivateChatContactView> contactTemplate, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions, ClickableItemsModel<PrivateChannel> privatesClickableItems, ClickableItemsModel<ChatMessagePair> clickableItemsModel, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__12_0() { }

	private void ResolveSelectedTab() { }

	public override void Update() { }

}

