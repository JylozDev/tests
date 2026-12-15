namespace Game.Global.Chat;

public class PrivateChannel
{
	public SystemChatMessageSource PredictedChat; //Field offset: 0x10
	public ChatChannelModel Channel; //Field offset: 0x18
	public long PublicId; //Field offset: 0x20
	public string Nickname; //Field offset: 0x28
	public bool IsTemporary; //Field offset: 0x30

	public PrivateChannel() { }

}

