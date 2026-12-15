namespace Game.Global;

public class SwitchRealmDialogView : MonoBehaviour
{
	internal enum RealmListState : int
	{
		EmptySearchResult = 0,
		HasResults = 1,
		Loading = 2,
		NoServersAvailable = 3,
	}

	[CompilerGenerated]
	[SerializeField]
	private InputFieldWithErrorView <SearchInput>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <SearchInputRegionPrefix>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <SearchConfirmationButton>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <SearchConfirmationButtonState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <RefreshButton>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LoadingView <RefreshLoadingView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <RegionLabel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <PingLabel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <RegionTooltipButton>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RegionTooltipContainer>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private SliceScrollView <RealmsScrollView>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[EnumInfo(typeof(RealmListState))]
	[SerializeField]
	private EnumStateElement<RealmListState> <RealmListStateElement>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ConfirmButton>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<LoadingStateElement> <ConfirmButtonLoadingState>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private GameObject <OvercrowdedRealmWarning>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <ScheduleHintButton>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private RealmScheduleTooltipView <ScheduleTooltipView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[Header("Friends")]
	[SerializeField]
	private SwitchRealmFriendsTooltipView <FriendsTooltipView>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <FriendsFilterToggle>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <FriendsStateGroup>k__BackingField; //Field offset: 0xB8

	public private CompositeButtonView ConfirmButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private EnumStateElement<LoadingStateElement> ConfirmButtonLoadingState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView FriendsFilterToggle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StateGroup FriendsStateGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SwitchRealmFriendsTooltipView FriendsTooltipView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject OvercrowdedRealmWarning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextMeshProUGUI PingLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RealmListState> RealmListStateElement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SliceScrollView RealmsScrollView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView RefreshButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadingView RefreshLoadingView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent RegionLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView RegionTooltipButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform RegionTooltipContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PointerButtonView ScheduleHintButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RealmScheduleTooltipView ScheduleTooltipView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView SearchConfirmationButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateElementBase SearchConfirmationButtonState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InputFieldWithErrorView SearchInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI SearchInputRegionPrefix
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SwitchRealmDialogView() { }

	[CompilerGenerated]
	public CompositeButtonView get_ConfirmButton() { }

	[CompilerGenerated]
	public EnumStateElement<LoadingStateElement> get_ConfirmButtonLoadingState() { }

	[CompilerGenerated]
	public ToggleStateView get_FriendsFilterToggle() { }

	[CompilerGenerated]
	public StateGroup get_FriendsStateGroup() { }

	[CompilerGenerated]
	public SwitchRealmFriendsTooltipView get_FriendsTooltipView() { }

	[CompilerGenerated]
	public GameObject get_OvercrowdedRealmWarning() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_PingLabel() { }

	[CompilerGenerated]
	public EnumStateElement<RealmListState> get_RealmListStateElement() { }

	[CompilerGenerated]
	public SliceScrollView get_RealmsScrollView() { }

	[CompilerGenerated]
	public CompositeButtonView get_RefreshButton() { }

	[CompilerGenerated]
	public LoadingView get_RefreshLoadingView() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_RegionLabel() { }

	[CompilerGenerated]
	public CompositeButtonView get_RegionTooltipButton() { }

	[CompilerGenerated]
	public RectTransform get_RegionTooltipContainer() { }

	[CompilerGenerated]
	public PointerButtonView get_ScheduleHintButton() { }

	[CompilerGenerated]
	public RealmScheduleTooltipView get_ScheduleTooltipView() { }

	[CompilerGenerated]
	public CompositeButtonView get_SearchConfirmationButton() { }

	[CompilerGenerated]
	public StateElementBase get_SearchConfirmationButtonState() { }

	[CompilerGenerated]
	public InputFieldWithErrorView get_SearchInput() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_SearchInputRegionPrefix() { }

	[CompilerGenerated]
	private void set_ConfirmButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ConfirmButtonLoadingState(EnumStateElement<LoadingStateElement> value) { }

	[CompilerGenerated]
	private void set_FriendsFilterToggle(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_FriendsStateGroup(StateGroup value) { }

	[CompilerGenerated]
	private void set_FriendsTooltipView(SwitchRealmFriendsTooltipView value) { }

	[CompilerGenerated]
	private void set_OvercrowdedRealmWarning(GameObject value) { }

	[CompilerGenerated]
	private void set_PingLabel(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_RealmListStateElement(EnumStateElement<RealmListState> value) { }

	[CompilerGenerated]
	private void set_RealmsScrollView(SliceScrollView value) { }

	[CompilerGenerated]
	private void set_RefreshButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_RefreshLoadingView(LoadingView value) { }

	[CompilerGenerated]
	private void set_RegionLabel(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_RegionTooltipButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_RegionTooltipContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_ScheduleHintButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_ScheduleTooltipView(RealmScheduleTooltipView value) { }

	[CompilerGenerated]
	private void set_SearchConfirmationButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_SearchConfirmationButtonState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_SearchInput(InputFieldWithErrorView value) { }

	[CompilerGenerated]
	private void set_SearchInputRegionPrefix(TextMeshProUGUI value) { }

}

