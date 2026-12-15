namespace Game.Global.Chat;

public class DataChatMessageSource : IUpdatedChatMessageSource, IChatMessageSource
{
	private readonly ChatMessagesData _chatMessagesData; //Field offset: 0x10
	private readonly BlackListModel _blackListModel; //Field offset: 0x18
	private readonly ChatSourceSettings _chatSourceSettings; //Field offset: 0x20
	private readonly BadWordsFilterModel _badWordsFilter; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly IChatAuthorColorRule[] _authorColorRules; //Field offset: 0x38
	private readonly bool _gatherInitialMessages; //Field offset: 0x40
	private readonly Func<Boolean> _isInited; //Field offset: 0x48
	private readonly int _capacity; //Field offset: 0x50
	private int _currentDataIndex; //Field offset: 0x54
	private long _sinceTs; //Field offset: 0x58
	[CompilerGenerated]
	private readonly List<ChatMessageModel> <NewMessageAdded>k__BackingField; //Field offset: 0x60

	public override List<ChatMessageModel> NewMessageAdded
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool ShouldRaiseNotification
	{
		 get { } //Length: 3
	}

	public DataChatMessageSource(ChatMessagesData chatMessagesData, BlackListModel blackListModel, BadWordsFilterModel badWordsFilter, ChatSourceSettings chatSourceSettings, INow now, IChatAuthorColorRule[] authorColorRules, bool gatherInitialMessages, Func<Boolean> isInited = null) { }

	public override void Clear() { }

	[CompilerGenerated]
	public override List<ChatMessageModel> get_NewMessageAdded() { }

	public override bool get_ShouldRaiseNotification() { }

	private int GetFirstDataIndex() { }

	private int GetNextIndex(int index) { }

	private int InitializeIndex() { }

	private void PostMessage(ChatMessageData messageData, bool useCurrentTime) { }

	private void PostMessagesInRange(int fromIndex, int toIndex) { }

	public override void Update() { }

}

