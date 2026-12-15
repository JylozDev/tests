namespace Game.Global.Chat;

public class PrivateChatTabViewUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly PrivateChatChannelsModel _privateChat; //Field offset: 0x18
	private readonly IUpdater _contactsViewUpdater; //Field offset: 0x20
	private readonly ChatDialogView _view; //Field offset: 0x28
	private readonly IComponentInstantiateContent<ChatMessageView> _messageTemplate; //Field offset: 0x30
	private readonly ChatViewDescription _chatViewDescription; //Field offset: 0x38
	private readonly UserColorViewDescriptions _userColorViewDescriptions; //Field offset: 0x40
	private readonly ClickableItemsModel<ChatMessagePair> _clickableMessages; //Field offset: 0x48
	private IRegisterDisposable _disposable; //Field offset: 0x50
	private IUpdater _updater; //Field offset: 0x58
	private PrivateChannel _wasSelected; //Field offset: 0x60

	public PrivateChatTabViewUpdater(GlobalModel globalModel, PrivateChatChannelsModel privateChat, ChatDialogView view, IComponentInstantiateContent<ChatMessageView> messageTemplate, IComponentInstantiateContent<PrivateChatContactView> contactTemplate, ClickableItemsModel<PrivateChannel> privatesClickableItems, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions, ClickableItemsModel<ChatMessagePair> clickableMessages, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	private void ResolveSelectedChannel() { }

	public override void Update() { }

}

