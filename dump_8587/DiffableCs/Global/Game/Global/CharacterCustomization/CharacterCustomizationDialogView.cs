namespace Game.Global.CharacterCustomization;

public class CharacterCustomizationDialogView : MonoBehaviour
{
	internal enum ConfirmButtonState : int
	{
		Default = 0,
		Loading = 1,
	}

	[CompilerGenerated]
	[Header("Header")]
	[SerializeField]
	private SkinCenterContainerView <Header>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterBreadcrumbView <Breadcrumb>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Contexts")]
	[SerializeField]
	private ScrollWithStickyHeadersView <ScrollWithStickyHeadersView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private SliceScrollView <SlicedScrollView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ScrollPositionByTabsState> <PositionState>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Header("Colors")]
	[SerializeField]
	private SkinCenterContainerView <PrimaryColorContainer>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <SecondaryColorContainer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <TertiaryColorContainer>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Header("Gender")]
	[SerializeField]
	private SkinCenterGenderToggleSwitchView <GenderToggleSwitch>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("Side Tabs")]
	[SerializeField]
	private SkinCenterContainerView <AppearanceSideTabs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <FAppearanceSideTabs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private List<ChosenTabView`1<IdentifiedProperty`1<CharacterTabDescription>>> <CharacterTabs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <LoadingIndicator>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private CameraDragInputView <DragInputView>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private CameraClickInputView <ClickInputView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private CameraHoverInputView <HoverInputView>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Confirm>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConfirmButtonState> <ConfirmState>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private GameObject <InputBlocker>k__BackingField; //Field offset: 0xB0

	public private SkinCenterContainerView AppearanceSideTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterBreadcrumbView Breadcrumb
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<ChosenTabView`1<IdentifiedProperty`1<CharacterTabDescription>>> CharacterTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CameraClickInputView ClickInputView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView Confirm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<ConfirmButtonState> ConfirmState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CameraDragInputView DragInputView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterContainerView FAppearanceSideTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterGenderToggleSwitchView GenderToggleSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterContainerView Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CameraHoverInputView HoverInputView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject InputBlocker
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterContainerView LoadingIndicator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private EnumStateElement<ScrollPositionByTabsState> PositionState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterContainerView PrimaryColorContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrollWithStickyHeadersView ScrollWithStickyHeadersView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterContainerView SecondaryColorContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SliceScrollView SlicedScrollView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterContainerView TertiaryColorContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterCustomizationDialogView() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_AppearanceSideTabs() { }

	[CompilerGenerated]
	public SkinCenterBreadcrumbView get_Breadcrumb() { }

	[CompilerGenerated]
	public List<ChosenTabView`1<IdentifiedProperty`1<CharacterTabDescription>>> get_CharacterTabs() { }

	[CompilerGenerated]
	public CameraClickInputView get_ClickInputView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Confirm() { }

	[CompilerGenerated]
	public EnumStateElement<ConfirmButtonState> get_ConfirmState() { }

	[CompilerGenerated]
	public CameraDragInputView get_DragInputView() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_FAppearanceSideTabs() { }

	[CompilerGenerated]
	public SkinCenterGenderToggleSwitchView get_GenderToggleSwitch() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_Header() { }

	[CompilerGenerated]
	public CameraHoverInputView get_HoverInputView() { }

	[CompilerGenerated]
	public GameObject get_InputBlocker() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_LoadingIndicator() { }

	[CompilerGenerated]
	public EnumStateElement<ScrollPositionByTabsState> get_PositionState() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_PrimaryColorContainer() { }

	[CompilerGenerated]
	public ScrollWithStickyHeadersView get_ScrollWithStickyHeadersView() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_SecondaryColorContainer() { }

	[CompilerGenerated]
	public SliceScrollView get_SlicedScrollView() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_TertiaryColorContainer() { }

	[CompilerGenerated]
	private void set_AppearanceSideTabs(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_Breadcrumb(SkinCenterBreadcrumbView value) { }

	[CompilerGenerated]
	private void set_CharacterTabs(List<ChosenTabView`1<IdentifiedProperty`1<CharacterTabDescription>>> value) { }

	[CompilerGenerated]
	private void set_ClickInputView(CameraClickInputView value) { }

	[CompilerGenerated]
	private void set_Confirm(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ConfirmState(EnumStateElement<ConfirmButtonState> value) { }

	[CompilerGenerated]
	private void set_DragInputView(CameraDragInputView value) { }

	[CompilerGenerated]
	private void set_FAppearanceSideTabs(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_GenderToggleSwitch(SkinCenterGenderToggleSwitchView value) { }

	[CompilerGenerated]
	private void set_Header(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_HoverInputView(CameraHoverInputView value) { }

	[CompilerGenerated]
	private void set_InputBlocker(GameObject value) { }

	[CompilerGenerated]
	private void set_LoadingIndicator(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_PositionState(EnumStateElement<ScrollPositionByTabsState> value) { }

	[CompilerGenerated]
	private void set_PrimaryColorContainer(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_ScrollWithStickyHeadersView(ScrollWithStickyHeadersView value) { }

	[CompilerGenerated]
	private void set_SecondaryColorContainer(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_SlicedScrollView(SliceScrollView value) { }

	[CompilerGenerated]
	private void set_TertiaryColorContainer(SkinCenterContainerView value) { }

}

