namespace Game.Global.Chat;

public class DataPrivateChatMessageSource : IUpdatedChatMessageSource, IChatMessageSource
{
	private readonly PrivateChatMessagesData _chatMessagesData; //Field offset: 0x10
	private readonly PrivateChatUsersData _chatUsersData; //Field offset: 0x18
	private readonly ChatSourceSettings _chatSourceSettings; //Field offset: 0x20
	private readonly BadWordsFilterModel _badWordsFilter; //Field offset: 0x28
	private readonly IChatAuthorColorRule[] _authorColorRules; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private long _sinceTs; //Field offset: 0x40
	[CompilerGenerated]
	private readonly List<ChatMessageModel> <NewMessageAdded>k__BackingField; //Field offset: 0x48

	public override List<ChatMessageModel> NewMessageAdded
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool ShouldRaiseNotification
	{
		 get { } //Length: 3
	}

	public DataPrivateChatMessageSource(PrivateChatMessagesData chatMessagesData, PrivateChatUsersData chatUsersData, ChatSourceSettings chatSourceSettings, BadWordsFilterModel badWordsFilter, INow now, IChatAuthorColorRule[] authorColorRules) { }

	public override void Clear() { }

	private ChatMessageModel CreateMessage(PrivateChatMessageData messageData) { }

	[CompilerGenerated]
	public override List<ChatMessageModel> get_NewMessageAdded() { }

	public override bool get_ShouldRaiseNotification() { }

	public override void Update() { }

}

