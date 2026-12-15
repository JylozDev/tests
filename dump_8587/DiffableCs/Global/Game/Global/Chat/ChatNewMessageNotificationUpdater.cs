namespace Game.Global.Chat;

public class ChatNewMessageNotificationUpdater : IUpdater
{
	private readonly ChatHudView _chatHudView; //Field offset: 0x10
	private readonly ChatsModel _chatsModel; //Field offset: 0x18

	public ChatNewMessageNotificationUpdater(ChatHudView chatHudView, ChatsModel chatsModel) { }

	private bool HasNotification() { }

	public override void Update() { }

}

