namespace Game.Global.Chat;

public class PrivateChatChannelsModel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public long publicId; //Field offset: 0x10
		public PrivateChatContext chatContext; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal IMessage <TryAddTemporaryChannel>b__0(string msg) { }

		internal bool <TryAddTemporaryChannel>b__1(ChatMessageModel msg) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public long publicId; //Field offset: 0x10
		public PrivateChatContext chatContext; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal bool <Refresh>b__0(ChatMessageModel msg) { }

		internal IMessage <Refresh>b__1(string msg) { }

		internal bool <Refresh>b__2(ChatMessageModel msg) { }

	}

	private const int _defaultCapacity = 50; //Field offset: 0x0
	private static readonly Predicate<ChatMessageModel> _alwaysFalse; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Dictionary<Int64, PrivateChannel> <PrivateChannels>k__BackingField; //Field offset: 0x10
	public PrivateChannel SelectedChannel; //Field offset: 0x18
	public bool IsAnyNotificationAllowed; //Field offset: 0x20
	public bool IsHiddenWhileEmpty; //Field offset: 0x21
	[CompilerGenerated]
	private readonly IChatAuthorColorRule[] <AuthorColorRules>k__BackingField; //Field offset: 0x28

	public IChatAuthorColorRule[] AuthorColorRules
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool HasNewMessageNotification
	{
		 get { } //Length: 358
	}

	public Dictionary<Int64, PrivateChannel> PrivateChannels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PrivateChatChannelsModel() { }

	private static bool Filter(ChatMessageModel msg, long publicId, PrivateChatContext chatContext) { }

	[CompilerGenerated]
	public IChatAuthorColorRule[] get_AuthorColorRules() { }

	public bool get_HasNewMessageNotification() { }

	[CompilerGenerated]
	public Dictionary<Int64, PrivateChannel> get_PrivateChannels() { }

	public void Refresh(long publicId, PrivateChatUserData userData, PrivateChatContext chatContext) { }

	public void Remove(long publicId) { }

	[CompilerGenerated]
	public void set_AuthorColorRules(IChatAuthorColorRule[] value) { }

	public void TryAddTemporaryChannel(long publicId, string nickname, PrivateChatContext chatContext) { }

}

