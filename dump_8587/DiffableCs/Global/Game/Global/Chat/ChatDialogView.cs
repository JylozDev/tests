namespace Game.Global.Chat;

public class ChatDialogView : MonoBehaviour
{
	internal enum ChatInputState : int
	{
		Common = 0,
		Blocked = 1,
		Private = 2,
	}

	internal enum ChatScreen : int
	{
		Messenger = 0,
		PrivatesList = 1,
	}

	internal enum ListState : int
	{
		ShowList = 0,
		ShowEmpty = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <ChatTitleLabel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private InputFieldView <ChatInput>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TMP_Text <CharacterLimitCounterLabel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TMP_Text <PrivateChatNicknameBreadcrumb>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <ChatInputWarning>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <MessagesParent>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PrivatesParent>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[EnumInfo(typeof(ChatScreen))]
	[SerializeField]
	private EnumStateElement<ChatScreen> <StateScreen>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[EnumInfo(typeof(ListState))]
	[SerializeField]
	private EnumStateElement<ListState> <StatePrivatesList>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[EnumInfo(typeof(ChatInputState))]
	[SerializeField]
	private EnumStateElement<ChatInputState> <StateChatInput>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BackToPrivatesList>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private ChatSegmentScroll <Scroll>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private UnderlineRenderer <HyperlinkCanvasRenderer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <PositionByMembersState>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private TabView<Unit> <General>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private TabView<Unit> <Party>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private TabView<Unit> <Private>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private TabView<Unit> <Clan>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private TabView<Unit> <Battle>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private TabView<Unit> <Police>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private ChatContextView <ChatContextView>k__BackingField; //Field offset: 0xC0

	public private ClickButtonView BackToPrivatesList
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TabView<Unit> Battle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TMP_Text CharacterLimitCounterLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ChatContextView ChatContextView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InputFieldView ChatInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent ChatInputWarning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent ChatTitleLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TabView<Unit> Clan
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TabView<Unit> General
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private UnderlineRenderer HyperlinkCanvasRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private RectTransform MessagesParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TabView<Unit> Party
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TabView<Unit> Police
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StateElementBase PositionByMembersState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TabView<Unit> Private
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TMP_Text PrivateChatNicknameBreadcrumb
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform PrivatesParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ChatSegmentScroll Scroll
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ChatInputState> StateChatInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ListState> StatePrivatesList
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ChatScreen> StateScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ChatDialogView() { }

	[CompilerGenerated]
	public ClickButtonView get_BackToPrivatesList() { }

	[CompilerGenerated]
	public TabView<Unit> get_Battle() { }

	[CompilerGenerated]
	public TMP_Text get_CharacterLimitCounterLabel() { }

	[CompilerGenerated]
	public ChatContextView get_ChatContextView() { }

	[CompilerGenerated]
	public InputFieldView get_ChatInput() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_ChatInputWarning() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_ChatTitleLabel() { }

	[CompilerGenerated]
	public TabView<Unit> get_Clan() { }

	[CompilerGenerated]
	public TabView<Unit> get_General() { }

	[CompilerGenerated]
	public UnderlineRenderer get_HyperlinkCanvasRenderer() { }

	[CompilerGenerated]
	public RectTransform get_MessagesParent() { }

	[CompilerGenerated]
	public TabView<Unit> get_Party() { }

	[CompilerGenerated]
	public TabView<Unit> get_Police() { }

	[CompilerGenerated]
	public StateElementBase get_PositionByMembersState() { }

	[CompilerGenerated]
	public TabView<Unit> get_Private() { }

	[CompilerGenerated]
	public TMP_Text get_PrivateChatNicknameBreadcrumb() { }

	[CompilerGenerated]
	public RectTransform get_PrivatesParent() { }

	[CompilerGenerated]
	public ChatSegmentScroll get_Scroll() { }

	[CompilerGenerated]
	public EnumStateElement<ChatInputState> get_StateChatInput() { }

	[CompilerGenerated]
	public EnumStateElement<ListState> get_StatePrivatesList() { }

	[CompilerGenerated]
	public EnumStateElement<ChatScreen> get_StateScreen() { }

	[CompilerGenerated]
	private void set_BackToPrivatesList(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Battle(TabView<Unit> value) { }

	[CompilerGenerated]
	private void set_CharacterLimitCounterLabel(TMP_Text value) { }

	[CompilerGenerated]
	private void set_ChatContextView(ChatContextView value) { }

	[CompilerGenerated]
	private void set_ChatInput(InputFieldView value) { }

	[CompilerGenerated]
	private void set_ChatInputWarning(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_ChatTitleLabel(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_Clan(TabView<Unit> value) { }

	[CompilerGenerated]
	private void set_General(TabView<Unit> value) { }

	[CompilerGenerated]
	private void set_HyperlinkCanvasRenderer(UnderlineRenderer value) { }

	[CompilerGenerated]
	private void set_MessagesParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_Party(TabView<Unit> value) { }

	[CompilerGenerated]
	private void set_Police(TabView<Unit> value) { }

	[CompilerGenerated]
	private void set_PositionByMembersState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_Private(TabView<Unit> value) { }

	[CompilerGenerated]
	private void set_PrivateChatNicknameBreadcrumb(TMP_Text value) { }

	[CompilerGenerated]
	private void set_PrivatesParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_Scroll(ChatSegmentScroll value) { }

	[CompilerGenerated]
	private void set_StateChatInput(EnumStateElement<ChatInputState> value) { }

	[CompilerGenerated]
	private void set_StatePrivatesList(EnumStateElement<ListState> value) { }

	[CompilerGenerated]
	private void set_StateScreen(EnumStateElement<ChatScreen> value) { }

}

