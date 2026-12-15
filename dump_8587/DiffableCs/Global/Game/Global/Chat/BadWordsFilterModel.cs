namespace Game.Global.Chat;

public class BadWordsFilterModel
{
	private readonly UserRegionModel _userRegion; //Field offset: 0x10
	private readonly ChatsModel _chatsModel; //Field offset: 0x18
	private ChatViewDescription _chatViewDescription; //Field offset: 0x20

	public BadWordsFilterModel(UserRegionModel userRegion, ChatsModel chatsModel) { }

	public string FilterBadWords(string message) { }

	public void SetChatViewDescription(ChatViewDescription chatViewDescription) { }

}

