namespace Game.Global.Chat;

public class ChatInputViewUpdater : IUpdater
{
	private readonly ChatDialogView _chatDialogView; //Field offset: 0x10
	private readonly WhitespacesTrimInputValidator _inputValidator; //Field offset: 0x18
	private readonly ChatDialogModel _dialogModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x30
	private readonly Text<Int64> _cooldownWarning; //Field offset: 0x38
	private readonly Text<Int64> _restrictedWarning; //Field offset: 0x40
	private readonly PrivateChatChannelsModel _privateChatChannels; //Field offset: 0x48
	private readonly GlobalModel _globalModel; //Field offset: 0x50
	private readonly InputHandlersManager _inputHandlers; //Field offset: 0x58
	private string _lastNickName; //Field offset: 0x60
	private ChatInputState _chatInputState; //Field offset: 0x68

	public ChatInputViewUpdater(ChatDialogView chatDialogView, WhitespacesTrimInputValidator inputValidator, GlobalModel globalModel, ChatDialogModel dialogModel, ChatViewDescription chatViewDescription, INow now, InputHandlersManager inputHandlers) { }

	private IText GetCooldownWarning(long cooldownEndTs) { }

	private IText GetWarning(NoInput noInput) { }

	public override void Update() { }

}

