namespace Game.Global.Chat;

public class ChatViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	private class RegionBadWordsFilters
	{
		[SerializeField]
		public string Region; //Field offset: 0x10
		[SerializeField]
		public BadWordsPostprocessorViewDescription[] Filters; //Field offset: 0x18

		public RegionBadWordsFilters() { }

	}

	[SerializeField]
	private AssetReference _keyboardMouseChat; //Field offset: 0x18
	[SerializeField]
	private AssetReference _keyboardMessage; //Field offset: 0x20
	[SerializeField]
	private AssetReference _keyboardMiniMessage; //Field offset: 0x28
	[SerializeField]
	private AssetReference _keyboardChatContact; //Field offset: 0x30
	[SerializeField]
	private AssetReference _keyboardChatContext; //Field offset: 0x38
	[SerializeField]
	private AssetReference _keyboardChatContextAction; //Field offset: 0x40
	[SerializeField]
	private AssetReference _keyboardBlackListDialog; //Field offset: 0x48
	[SerializeField]
	private AssetReference _keyboardBlackListItem; //Field offset: 0x50
	[SerializeField]
	[Space]
	private AssetReference _touchChat; //Field offset: 0x58
	[SerializeField]
	private AssetReference _touchMessage; //Field offset: 0x60
	[SerializeField]
	private AssetReference _touchMiniMessage; //Field offset: 0x68
	[SerializeField]
	private AssetReference _touchChatContact; //Field offset: 0x70
	[SerializeField]
	private AssetReference _touchChatContext; //Field offset: 0x78
	[SerializeField]
	private AssetReference _touchChatContextAction; //Field offset: 0x80
	[SerializeField]
	private AssetReference _touchBlackListDialog; //Field offset: 0x88
	[SerializeField]
	private AssetReference _touchBlackListItem; //Field offset: 0x90
	[CompilerGenerated]
	private CachedLoadedComponentContent<ChatDialogView> <KeyboardChat>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private PooledLoadedComponentContent<ChatMessageView> <KeyboardMessage>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ChatMessageView> <KeyboardMiniMessage>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private PooledLoadedComponentContent<PrivateChatContactView> <KeyboardChatContact>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private CachedLoadedComponentContent<ChatContextView> <KeyboardChatContext>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ButtonView> <KeyboardChatContextAction>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private CachedLoadedComponentContent<BlackListDialogView> <KeyboardBlackListDialogView>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private PooledLoadedComponentContent<BlackListItemView> <KeyboardBlackListItemView>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private CachedLoadedComponentContent<ChatDialogView> <TouchChat>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ChatMessageView> <TouchMessage>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ChatMessageView> <TouchMiniMessage>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private PooledLoadedComponentContent<PrivateChatContactView> <TouchChatContact>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private CachedLoadedComponentContent<ChatContextView> <TouchChatContext>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ButtonView> <TouchChatContextAction>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private CachedLoadedComponentContent<BlackListDialogView> <TouchBlackListDialogView>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private PooledLoadedComponentContent<BlackListItemView> <TouchBlackListItemView>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private ChatLocalization <ChatLocalization>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private ChatColorsViewDescription <ChatColorsViewDescription>k__BackingField; //Field offset: 0x120
	[SerializeField]
	[Space]
	private List<RegionBadWordsFilters> _badWordsFiltersByRegion; //Field offset: 0x128
	[SerializeField]
	private RegionBadWordsFilters _fallbackBadWordsFilters; //Field offset: 0x130
	[SerializeField]
	private String[] _spamWords; //Field offset: 0x138
	[SerializeField]
	private String[] _spamLinkPatterns; //Field offset: 0x140
	private readonly Dictionary<String, BadWordsPostprocessorViewDescription[]> _badWordsFilters; //Field offset: 0x148

	public private ChatColorsViewDescription ChatColorsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ChatLocalization ChatLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<BlackListDialogView> KeyboardBlackListDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<BlackListItemView> KeyboardBlackListItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ChatDialogView> KeyboardChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PrivateChatContactView> KeyboardChatContact
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ChatContextView> KeyboardChatContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ButtonView> KeyboardChatContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ChatMessageView> KeyboardMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ChatMessageView> KeyboardMiniMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public IReadOnlyList<String> SpamLinkPatterns
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<String> SpamWords
	{
		 get { } //Length: 8
	}

	public private CachedLoadedComponentContent<BlackListDialogView> TouchBlackListDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<BlackListItemView> TouchBlackListItemView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ChatDialogView> TouchChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PrivateChatContactView> TouchChatContact
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<ChatContextView> TouchChatContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ButtonView> TouchChatContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ChatMessageView> TouchMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ChatMessageView> TouchMiniMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public ChatViewDescription() { }

	[CompilerGenerated]
	public ChatColorsViewDescription get_ChatColorsViewDescription() { }

	[CompilerGenerated]
	public ChatLocalization get_ChatLocalization() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<BlackListDialogView> get_KeyboardBlackListDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BlackListItemView> get_KeyboardBlackListItemView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ChatDialogView> get_KeyboardChat() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PrivateChatContactView> get_KeyboardChatContact() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ChatContextView> get_KeyboardChatContext() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ButtonView> get_KeyboardChatContextAction() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ChatMessageView> get_KeyboardMessage() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ChatMessageView> get_KeyboardMiniMessage() { }

	public IReadOnlyList<String> get_SpamLinkPatterns() { }

	public IReadOnlyList<String> get_SpamWords() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<BlackListDialogView> get_TouchBlackListDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BlackListItemView> get_TouchBlackListItemView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ChatDialogView> get_TouchChat() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PrivateChatContactView> get_TouchChatContact() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ChatContextView> get_TouchChatContext() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ButtonView> get_TouchChatContextAction() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ChatMessageView> get_TouchMessage() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ChatMessageView> get_TouchMiniMessage() { }

	public BadWordsPostprocessorViewDescription[] GetBadWordsFilters(string region) { }

	[CompilerGenerated]
	private void set_ChatColorsViewDescription(ChatColorsViewDescription value) { }

	[CompilerGenerated]
	private void set_ChatLocalization(ChatLocalization value) { }

	[CompilerGenerated]
	private void set_KeyboardBlackListDialogView(CachedLoadedComponentContent<BlackListDialogView> value) { }

	[CompilerGenerated]
	private void set_KeyboardBlackListItemView(PooledLoadedComponentContent<BlackListItemView> value) { }

	[CompilerGenerated]
	private void set_KeyboardChat(CachedLoadedComponentContent<ChatDialogView> value) { }

	[CompilerGenerated]
	private void set_KeyboardChatContact(PooledLoadedComponentContent<PrivateChatContactView> value) { }

	[CompilerGenerated]
	private void set_KeyboardChatContext(CachedLoadedComponentContent<ChatContextView> value) { }

	[CompilerGenerated]
	private void set_KeyboardChatContextAction(PooledLoadedComponentContent<ButtonView> value) { }

	[CompilerGenerated]
	private void set_KeyboardMessage(PooledLoadedComponentContent<ChatMessageView> value) { }

	[CompilerGenerated]
	private void set_KeyboardMiniMessage(PooledLoadedComponentContent<ChatMessageView> value) { }

	[CompilerGenerated]
	private void set_TouchBlackListDialogView(CachedLoadedComponentContent<BlackListDialogView> value) { }

	[CompilerGenerated]
	private void set_TouchBlackListItemView(PooledLoadedComponentContent<BlackListItemView> value) { }

	[CompilerGenerated]
	private void set_TouchChat(CachedLoadedComponentContent<ChatDialogView> value) { }

	[CompilerGenerated]
	private void set_TouchChatContact(PooledLoadedComponentContent<PrivateChatContactView> value) { }

	[CompilerGenerated]
	private void set_TouchChatContext(CachedLoadedComponentContent<ChatContextView> value) { }

	[CompilerGenerated]
	private void set_TouchChatContextAction(PooledLoadedComponentContent<ButtonView> value) { }

	[CompilerGenerated]
	private void set_TouchMessage(PooledLoadedComponentContent<ChatMessageView> value) { }

	[CompilerGenerated]
	private void set_TouchMiniMessage(PooledLoadedComponentContent<ChatMessageView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

