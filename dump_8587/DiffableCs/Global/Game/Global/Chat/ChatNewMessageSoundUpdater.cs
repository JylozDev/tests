namespace Game.Global.Chat;

public class ChatNewMessageSoundUpdater : IUpdater
{
	private const long _cooldown = 0; //Field offset: 0x0
	private readonly ChatsModel _chatsModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly ChatDialogModel _chatDialog; //Field offset: 0x20
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private long _cooldownEndTs; //Field offset: 0x38

	public ChatNewMessageSoundUpdater(GlobalModel globalModel, ChatDialogModel chatDialog) { }

	private void CheckForNewMessageSound(ChatChannelModel channel, long publicId, long now) { }

	private void PlaySound(long now) { }

	public override void Update() { }

}

