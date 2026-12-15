namespace Game.Global.Chat;

public class ChatChannelModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__45_0(ChatMessageModel _) { }

	}

	private static readonly Predicate<ChatMessageModel> _alwaysTrue; //Field offset: 0x0
	private readonly int _capacity; //Field offset: 0x10
	private readonly List<ChatMessageModel> _addedGen0; //Field offset: 0x18
	private readonly List<ChatMessageModel> _addedGen1; //Field offset: 0x20
	private readonly Dictionary<Int64, HashSet`1<String>> _spamTexts; //Field offset: 0x28
	public readonly SortedList<Int32, IChatMessageSource> Sources; //Field offset: 0x30
	public readonly List<ChatMessageModel> Messages; //Field offset: 0x38
	public Predicate<ChatMessageModel> Filter; //Field offset: 0x40
	public ChatInputModel ChatInputModel; //Field offset: 0x48
	private bool _hasNotification; //Field offset: 0x50
	private bool _isReorderedGen0; //Field offset: 0x51
	private bool _isReorderedGen1; //Field offset: 0x52
	public long SinceTs; //Field offset: 0x58
	[CompilerGenerated]
	private long <LastMessageReceivedTs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IChatAuthorColorRule[] <AuthorColorRules>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ChatSpamRules <SpamRules>k__BackingField; //Field offset: 0x70
	public bool IsNotificationAllowed; //Field offset: 0x78
	public bool IsHiddenWhileEmpty; //Field offset: 0x79

	public IChatAuthorColorRule[] AuthorColorRules
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int Capacity
	{
		 get { } //Length: 95
	}

	public bool HasNewMessageNotification
	{
		 get { } //Length: 14
	}

	public bool IsReordered
	{
		 get { } //Length: 5
	}

	public private long LastMessageReceivedTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public List<ChatMessageModel> MessagesToPrint
	{
		 get { } //Length: 5
	}

	public ChatSpamRules SpamRules
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static ChatChannelModel() { }

	public ChatChannelModel(int capacity) { }

	private void AddMessage(ChatMessageModel message) { }

	public void AddMessages(IEnumerable<ChatMessageModel> messages) { }

	public void Clear() { }

	[CompilerGenerated]
	public IChatAuthorColorRule[] get_AuthorColorRules() { }

	public int get_Capacity() { }

	public bool get_HasNewMessageNotification() { }

	public bool get_IsReordered() { }

	[CompilerGenerated]
	public long get_LastMessageReceivedTs() { }

	public List<ChatMessageModel> get_MessagesToPrint() { }

	[CompilerGenerated]
	public ChatSpamRules get_SpamRules() { }

	private int GetInsertIndex(long ts) { }

	public void IncrementGeneration() { }

	private bool IsSpam(ChatMessageModel message) { }

	public void IterateSources() { }

	private bool RemoveAuthorMessagesWithText(long authorPublicId, string text) { }

	[CompilerGenerated]
	public void set_AuthorColorRules(IChatAuthorColorRule[] value) { }

	[CompilerGenerated]
	private void set_LastMessageReceivedTs(long value) { }

	[CompilerGenerated]
	public void set_SpamRules(ChatSpamRules value) { }

	public void SetHasNewMessageNotification(bool hasNewMessageNotification) { }

}

