namespace Game.Global.Chat;

public class ChatsModel
{
	public readonly List<ChatChannelModel> Channels; //Field offset: 0x10
	public readonly ChatChannelModel Global; //Field offset: 0x18
	public readonly ChatChannelModel Battle; //Field offset: 0x20
	public readonly ChatChannelModel ShooterPolice; //Field offset: 0x28
	public readonly ChatChannelModel Party; //Field offset: 0x30
	public readonly ChatChannelModel Clan; //Field offset: 0x38
	public readonly PrivateChatChannelsModel PrivateChannels; //Field offset: 0x40
	[CompilerGenerated]
	private ChatNotificationPreference <ChatNotificationPreference>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private SystemChatPreference <SystemChatFilterPreference>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private bool <ShowMiniChat>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <EnableBadWordFilter>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private bool <ShouldShowInitialMessagesInGlobalChat>k__BackingField; //Field offset: 0x52

	public ChatNotificationPreference ChatNotificationPreference
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool EnableBadWordFilter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool ShouldShowInitialMessagesInGlobalChat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool ShowMiniChat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SystemChatPreference SystemChatFilterPreference
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ChatsModel(PublicIdModel publicIdModel, PartyModel partyModel, PlayerPrefsModel playerPrefsModel, ChatSpamRules spamRules) { }

	private ChatChannelModel Add(ChatChannelModel model) { }

	[CompilerGenerated]
	public ChatNotificationPreference get_ChatNotificationPreference() { }

	[CompilerGenerated]
	public bool get_EnableBadWordFilter() { }

	[CompilerGenerated]
	public bool get_ShouldShowInitialMessagesInGlobalChat() { }

	[CompilerGenerated]
	public bool get_ShowMiniChat() { }

	[CompilerGenerated]
	public SystemChatPreference get_SystemChatFilterPreference() { }

	[CompilerGenerated]
	public void set_ChatNotificationPreference(ChatNotificationPreference value) { }

	[CompilerGenerated]
	public void set_EnableBadWordFilter(bool value) { }

	[CompilerGenerated]
	public void set_ShouldShowInitialMessagesInGlobalChat(bool value) { }

	[CompilerGenerated]
	public void set_ShowMiniChat(bool value) { }

	[CompilerGenerated]
	public void set_SystemChatFilterPreference(SystemChatPreference value) { }

}

