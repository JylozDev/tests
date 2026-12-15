namespace Models.References.Chat;

[BinarySerializable]
public class ChatConfig
{
	[CompilerGenerated]
	private readonly int <MaxMessageLength>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <LocationChatMaxMessagesCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <PartyChatMaxMessagesCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <ClanChatMaxMessagesCount>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <CopsChatMaxMessagesCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <PrivateChatMaxMessagesCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <RealmChatMaxMessagesCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <PrivateChatUsersCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly long <PrivateChatExpirationTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <BlacklistSize>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <SendMessageExpiringResource>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <SendMessageInRealmExpiringResource>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <ChatRequiredImprisonmentYears>k__BackingField; //Field offset: 0x50

	public int BlacklistSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ChatRequiredImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ClanChatMaxMessagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CopsChatMaxMessagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int LocationChatMaxMessagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxMessageLength
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int PartyChatMaxMessagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long PrivateChatExpirationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int PrivateChatMaxMessagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int PrivateChatUsersCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RealmChatMaxMessagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ExpiringResourceDescription SendMessageExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription SendMessageInRealmExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChatConfig(int maxMessageLength, int locationChatMaxMessagesCount, int partyChatMaxMessagesCount, int clanChatMaxMessagesCount, int copsChatMaxMessagesCount, int privateChatMaxMessagesCount, int realmChatMaxMessagesCount, int privateChatUsersCount, long privateChatExpirationTime, int blacklistSize, ExpiringResourceDescription sendMessageExpiringResource, ExpiringResourceDescription sendMessageInRealmExpiringResource, int chatRequiredImprisonmentYears) { }

	[CompilerGenerated]
	public int get_BlacklistSize() { }

	[CompilerGenerated]
	public int get_ChatRequiredImprisonmentYears() { }

	[CompilerGenerated]
	public int get_ClanChatMaxMessagesCount() { }

	[CompilerGenerated]
	public int get_CopsChatMaxMessagesCount() { }

	[CompilerGenerated]
	public int get_LocationChatMaxMessagesCount() { }

	[CompilerGenerated]
	public int get_MaxMessageLength() { }

	[CompilerGenerated]
	public int get_PartyChatMaxMessagesCount() { }

	[CompilerGenerated]
	public long get_PrivateChatExpirationTime() { }

	[CompilerGenerated]
	public int get_PrivateChatMaxMessagesCount() { }

	[CompilerGenerated]
	public int get_PrivateChatUsersCount() { }

	[CompilerGenerated]
	public int get_RealmChatMaxMessagesCount() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_SendMessageExpiringResource() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_SendMessageInRealmExpiringResource() { }

}

