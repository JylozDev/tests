namespace Game.Global.Chat;

public class MiniChatActiveUpdater : IUpdater
{
	private readonly ChatsModel _chatsModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly ChatHudView _chatHudView; //Field offset: 0x20
	private readonly bool _hasState; //Field offset: 0x28
	private readonly ChatDialogModel _chatDialogModel; //Field offset: 0x30
	private bool _showMiniChat; //Field offset: 0x38
	private int _membersCount; //Field offset: 0x3C

	public MiniChatActiveUpdater(GlobalModel globalModel, ChatHudView chatHudView) { }

	public override void Update() { }

}

