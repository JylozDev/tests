namespace Game.Global.Chat;

public class DuplicateChatInGeneralUpdater : IUpdater
{
	private readonly ChatsModel _chats; //Field offset: 0x10
	private readonly IChatMessageSource _chatMessageSource; //Field offset: 0x18
	private readonly SystemChatPreference _chatId; //Field offset: 0x20
	private readonly int _order; //Field offset: 0x24
	private bool _wasDuplicating; //Field offset: 0x28

	public DuplicateChatInGeneralUpdater(ChatsModel chats, IChatMessageSource chatMessageSource, SystemChatPreference chatId, IRegisterDisposable registerDisposable, int order) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

