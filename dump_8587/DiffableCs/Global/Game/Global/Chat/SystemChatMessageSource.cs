namespace Game.Global.Chat;

public class SystemChatMessageSource : IChatMessageSource
{
	internal struct Builder
	{
		private SystemChatMessageSource _source; //Field offset: 0x0
		private ChatMessageModel _message; //Field offset: 0x8

		public Builder(SystemChatMessageSource source, ChatMessageModel message) { }

		public Builder AttachUser(long publicId, string clanTag, string nickname) { }

		public void Print() { }

		public Builder WithAuthor(string author, UserColorType authorNicknameColorType, string clanTag = "", long publicId = 0) { }

		public Builder WithTime(long receiveTs) { }

	}

	[CompilerGenerated]
	private readonly List<ChatMessageModel> <NewMessageAdded>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <ShouldRaiseNotification>k__BackingField; //Field offset: 0x18

	public override List<ChatMessageModel> NewMessageAdded
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool ShouldRaiseNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SystemChatMessageSource(bool shouldRaiseNotification) { }

	public override void Clear() { }

	[CompilerGenerated]
	public override List<ChatMessageModel> get_NewMessageAdded() { }

	[CompilerGenerated]
	public override bool get_ShouldRaiseNotification() { }

	public Builder NewMessage(string message, ChatMessageType type) { }

}

