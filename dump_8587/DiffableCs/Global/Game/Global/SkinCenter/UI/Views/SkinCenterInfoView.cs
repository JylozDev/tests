namespace Game.Global.SkinCenter.UI.Views;

public class SkinCenterInfoView : SkinCenterContainerView
{
	internal enum Availability : int
	{
		Available = 0,
		Imprisonment = 1,
		Achievement = 2,
	}

	[CompilerGenerated]
	[Header("Top")]
	[SerializeField]
	private EnumStateElement<RarityItem> <Rare>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Name>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ReputationButton>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BuyFor>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <Currency>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <ImprisonmentRequirement>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <AchievementRequirement>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <AchievementDescriptionLabel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Image <AchievementIcon>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <ImprisonmentContainer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <AchievementContainer>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<Availability> <AvailabilityState>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private GameObject <AchievementProgressContainer>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <BuyForContainer>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterTattooInfoView <TattooInfoView>k__BackingField; //Field offset: 0xA8

	public private SkinCenterContainerView AchievementContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextMeshProUGUI AchievementDescriptionLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Image AchievementIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject AchievementProgressContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int32, Int32> AchievementRequirement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<Availability> AvailabilityState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView BuyFor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterContainerView BuyForContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Money> Currency
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterContainerView ImprisonmentContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private TextLabel<Int32> ImprisonmentRequirement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RarityItem> Rare
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView ReputationButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterTattooInfoView TattooInfoView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public SkinCenterInfoView() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_AchievementContainer() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_AchievementDescriptionLabel() { }

	[CompilerGenerated]
	public Image get_AchievementIcon() { }

	[CompilerGenerated]
	public GameObject get_AchievementProgressContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_AchievementRequirement() { }

	[CompilerGenerated]
	public EnumStateElement<Availability> get_AvailabilityState() { }

	[CompilerGenerated]
	public ClickButtonView get_BuyFor() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_BuyForContainer() { }

	[CompilerGenerated]
	public TextLabel<Money> get_Currency() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_ImprisonmentContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_ImprisonmentRequirement() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Name() { }

	[CompilerGenerated]
	public EnumStateElement<RarityItem> get_Rare() { }

	[CompilerGenerated]
	public ClickButtonView get_ReputationButton() { }

	[CompilerGenerated]
	public SkinCenterTattooInfoView get_TattooInfoView() { }

	[CompilerGenerated]
	private void set_AchievementContainer(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_AchievementDescriptionLabel(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_AchievementIcon(Image value) { }

	[CompilerGenerated]
	private void set_AchievementProgressContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_AchievementRequirement(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_AvailabilityState(EnumStateElement<Availability> value) { }

	[CompilerGenerated]
	private void set_BuyFor(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_BuyForContainer(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_Currency(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_ImprisonmentContainer(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_ImprisonmentRequirement(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_Rare(EnumStateElement<RarityItem> value) { }

	[CompilerGenerated]
	private void set_ReputationButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_TattooInfoView(SkinCenterTattooInfoView value) { }

}

