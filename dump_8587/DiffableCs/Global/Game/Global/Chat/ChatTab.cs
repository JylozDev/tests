namespace Game.Global.Chat;

[Nullable(0)]
[NullableContext(1)]
public abstract class ChatTab : IEquatable<ChatTab>
{
	[NullableContext(0)]
	internal class Channel : ChatTab, IEquatable<Channel>
	{
		[CompilerGenerated]
		private readonly ChatChannelModel <ChatChannel>k__BackingField; //Field offset: 0x10

		public ChatChannelModel ChatChannel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public Channel(ChatChannelModel ChatChannel) { }

		[CompilerGenerated]
		protected Channel(Channel original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ChatTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out ChatChannelModel ChatChannel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ChatTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Channel other) { }

		[CompilerGenerated]
		public ChatChannelModel get_ChatChannel() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		public virtual bool HasNewMessage() { }

		public virtual bool IsHidden() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Channel left, Channel right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Channel left, Channel right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ChatChannel(ChatChannelModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class PrivateList : ChatTab, IEquatable<PrivateList>
	{
		[CompilerGenerated]
		private readonly PrivateChatChannelsModel <PrivatesList>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public PrivateChatChannelsModel PrivatesList
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public PrivateList(PrivateChatChannelsModel PrivatesList) { }

		[CompilerGenerated]
		protected PrivateList(PrivateList original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ChatTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out PrivateChatChannelsModel PrivatesList) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ChatTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PrivateList other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public PrivateChatChannelsModel get_PrivatesList() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		public virtual bool HasNewMessage() { }

		public virtual bool IsHidden() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PrivateList left, PrivateList right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PrivateList left, PrivateList right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_PrivatesList(PrivateChatChannelsModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	protected ChatTab() { }

	[CompilerGenerated]
	protected ChatTab(ChatTab original) { }

	[CompilerGenerated]
	public abstract ChatTab <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ChatTab other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	public abstract bool HasNewMessage() { }

	public abstract bool IsHidden() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ChatTab left, ChatTab right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ChatTab left, ChatTab right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

