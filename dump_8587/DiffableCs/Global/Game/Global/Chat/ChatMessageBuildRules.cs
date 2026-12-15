namespace Game.Global.Chat;

public class ChatMessageBuildRules
{
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x10
	private readonly ChatViewDescription _chatViewDescription; //Field offset: 0x18
	private readonly UserColorViewDescriptions _userColorViewDescriptions; //Field offset: 0x20

	public ChatMessageBuildRules(PublicIdModel publicIdModel, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions) { }

	public string BuildAuthor(ChatMessageModel message) { }

	public string BuildTime(ChatMessageModel message) { }

	public ParseSafety GetChatParseSafety(ChatMessageType type) { }

}

