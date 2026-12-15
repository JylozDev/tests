namespace Game.Global.Reputation;

public class ReputationDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <BackHintCompositeButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <ClothesToggle>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ButtonPrevious>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ButtonNext>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Header("Info")]
	[SerializeField]
	private EnumStateElement<RarityItem> <Rare>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <NameText>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <DescriptionText>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <NameSetText>k__BackingField; //Field offset: 0x58
	[SerializeField]
	[Space]
	private TextLabel<Int32> _buttonGetText; //Field offset: 0x60
	[SerializeField]
	private TextLabel<Int32> _buttonDisableGetText; //Field offset: 0x68
	[SerializeField]
	private TextLabel<Int32> _buttonReceiveText; //Field offset: 0x70
	[SerializeField]
	private TextLabel<Int32> _buttonDisableReceiveText; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <ButtonView>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <InfoButton>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <SkinCenterButton>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ReadyObject>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private GameObject <PrisonCondition>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private TextLabel<Int32, Int32> <ProgressText>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Header("Contexts")]
	[SerializeField]
	private Transform <Container>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private TermImprisonmentView <TermImprisonmentView>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <ScrollRect>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <FinalRewardButton>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private RareView <FinalRewardRare>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private PersonalNotificationView <Notification>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[Header("BlackScreen")]
	[SerializeField]
	private BlackScreenView <BlackScreen>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[Header("Gender")]
	[SerializeField]
	private SkinCenterGenderToggleSwitchView <GenderToggleSwitch>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <LoadingIndicator>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private CameraDragInputView <DragInputView>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private CameraClickInputView <ClickInputView>k__BackingField; //Field offset: 0x100

	public private CompositeButtonView BackHintCompositeButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BlackScreenView BlackScreen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView ButtonNext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView ButtonPrevious
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private CameraClickInputView ClickInputView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView ClothesToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform Container
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizeStringEvent DescriptionText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CameraDragInputView DragInputView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView FinalRewardButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RareView FinalRewardRare
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterGenderToggleSwitchView GenderToggleSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView InfoButton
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
		private set { } //Length: 19
	}

	public private LocalizeStringEvent NameSetText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent NameText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PersonalNotificationView Notification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject PrisonCondition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int32, Int32> ProgressText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<RarityItem> Rare
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject ReadyObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ScrollRect ScrollRect
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView SkinCenterButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TermImprisonmentView TermImprisonmentView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public ReputationDialogView() { }

	[CompilerGenerated]
	public CompositeButtonView get_BackHintCompositeButton() { }

	[CompilerGenerated]
	public BlackScreenView get_BlackScreen() { }

	[CompilerGenerated]
	public CompositeButtonView get_ButtonNext() { }

	[CompilerGenerated]
	public CompositeButtonView get_ButtonPrevious() { }

	[CompilerGenerated]
	public ButtonView get_ButtonView() { }

	[CompilerGenerated]
	public CameraClickInputView get_ClickInputView() { }

	[CompilerGenerated]
	public ToggleStateView get_ClothesToggle() { }

	[CompilerGenerated]
	public Transform get_Container() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_DescriptionText() { }

	[CompilerGenerated]
	public CameraDragInputView get_DragInputView() { }

	[CompilerGenerated]
	public ClickButtonView get_FinalRewardButton() { }

	[CompilerGenerated]
	public RareView get_FinalRewardRare() { }

	[CompilerGenerated]
	public SkinCenterGenderToggleSwitchView get_GenderToggleSwitch() { }

	[CompilerGenerated]
	public ClickButtonView get_InfoButton() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_LoadingIndicator() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_NameSetText() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_NameText() { }

	[CompilerGenerated]
	public PersonalNotificationView get_Notification() { }

	[CompilerGenerated]
	public GameObject get_PrisonCondition() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_ProgressText() { }

	[CompilerGenerated]
	public EnumStateElement<RarityItem> get_Rare() { }

	[CompilerGenerated]
	public GameObject get_ReadyObject() { }

	[CompilerGenerated]
	public ScrollRect get_ScrollRect() { }

	[CompilerGenerated]
	public CompositeButtonView get_SkinCenterButton() { }

	[CompilerGenerated]
	public TermImprisonmentView get_TermImprisonmentView() { }

	[CompilerGenerated]
	private void set_BackHintCompositeButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_BlackScreen(BlackScreenView value) { }

	[CompilerGenerated]
	private void set_ButtonNext(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonPrevious(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonView(ButtonView value) { }

	[CompilerGenerated]
	private void set_ClickInputView(CameraClickInputView value) { }

	[CompilerGenerated]
	private void set_ClothesToggle(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_Container(Transform value) { }

	[CompilerGenerated]
	private void set_DescriptionText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_DragInputView(CameraDragInputView value) { }

	[CompilerGenerated]
	private void set_FinalRewardButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_FinalRewardRare(RareView value) { }

	[CompilerGenerated]
	private void set_GenderToggleSwitch(SkinCenterGenderToggleSwitchView value) { }

	[CompilerGenerated]
	private void set_InfoButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_LoadingIndicator(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_NameSetText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_NameText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_Notification(PersonalNotificationView value) { }

	[CompilerGenerated]
	private void set_PrisonCondition(GameObject value) { }

	[CompilerGenerated]
	private void set_ProgressText(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_Rare(EnumStateElement<RarityItem> value) { }

	[CompilerGenerated]
	private void set_ReadyObject(GameObject value) { }

	[CompilerGenerated]
	private void set_ScrollRect(ScrollRect value) { }

	[CompilerGenerated]
	private void set_SkinCenterButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_TermImprisonmentView(TermImprisonmentView value) { }

	public void SetTattooGrade(int tattooGrade, bool isActive, bool isTattoo) { }

}

