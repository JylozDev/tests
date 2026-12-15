namespace Game.Global.Chat;

public class ClearSelectedChatNotificationUpdater : IUpdater
{
	private readonly ChatDialogModel _chatDialog; //Field offset: 0x10
	private readonly ChatsModel _chatsModel; //Field offset: 0x18

	public ClearSelectedChatNotificationUpdater(ChatDialogModel chatDialog, ChatsModel chatsModel) { }

	public override void Update() { }

}

