namespace Game.Global.BattlePass;

public class BattlePassPremiumDialogView : MonoBehaviour
{
	[SerializeField]
	private ScrollRect[] _rewardsScrolls; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <Background>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <BackButton>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private BattlePassSeasonHeaderView <Season>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Header("---Premium---")]
	[SerializeField]
	private TextLabel<Int32> <PremiumStartingRewardsTitle>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PremiumStartingRewardsContainer>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Boolean> <PremiumUnlockedRewardsTitle>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PremiumUnlockedRewardsContainer>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PremiumMainRewardContainer>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private PriceButtonView <BuyPremiumButton>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private GameObject <PremiumPurchased>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[Header("---PremiumPlus---")]
	[SerializeField]
	private TextLabel<Int32> <PremiumPlusRewardsTitle>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PremiumPlusMainRewardContainer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PremiumPlusRewardsContainer>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private PriceButtonView <BuyPremiumPlusButton>k__BackingField; //Field offset: 0x90

	public private CompositeButtonView BackButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView Background
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PriceButtonView BuyPremiumButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PriceButtonView BuyPremiumPlusButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool IsScrolling
	{
		 get { } //Length: 245
	}

	public private RectTransform PremiumMainRewardContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform PremiumPlusMainRewardContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private RectTransform PremiumPlusRewardsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int32> PremiumPlusRewardsTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject PremiumPurchased
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform PremiumStartingRewardsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> PremiumStartingRewardsTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform PremiumUnlockedRewardsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32, Boolean> PremiumUnlockedRewardsTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BattlePassSeasonHeaderView Season
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattlePassPremiumDialogView() { }

	[CompilerGenerated]
	public CompositeButtonView get_BackButton() { }

	[CompilerGenerated]
	public ClickButtonView get_Background() { }

	[CompilerGenerated]
	public PriceButtonView get_BuyPremiumButton() { }

	[CompilerGenerated]
	public PriceButtonView get_BuyPremiumPlusButton() { }

	public bool get_IsScrolling() { }

	[CompilerGenerated]
	public RectTransform get_PremiumMainRewardContainer() { }

	[CompilerGenerated]
	public RectTransform get_PremiumPlusMainRewardContainer() { }

	[CompilerGenerated]
	public RectTransform get_PremiumPlusRewardsContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_PremiumPlusRewardsTitle() { }

	[CompilerGenerated]
	public GameObject get_PremiumPurchased() { }

	[CompilerGenerated]
	public RectTransform get_PremiumStartingRewardsContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_PremiumStartingRewardsTitle() { }

	[CompilerGenerated]
	public RectTransform get_PremiumUnlockedRewardsContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32, Boolean> get_PremiumUnlockedRewardsTitle() { }

	[CompilerGenerated]
	public BattlePassSeasonHeaderView get_Season() { }

	[CompilerGenerated]
	private void set_BackButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Background(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_BuyPremiumButton(PriceButtonView value) { }

	[CompilerGenerated]
	private void set_BuyPremiumPlusButton(PriceButtonView value) { }

	[CompilerGenerated]
	private void set_PremiumMainRewardContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_PremiumPlusMainRewardContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_PremiumPlusRewardsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_PremiumPlusRewardsTitle(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_PremiumPurchased(GameObject value) { }

	[CompilerGenerated]
	private void set_PremiumStartingRewardsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_PremiumStartingRewardsTitle(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_PremiumUnlockedRewardsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_PremiumUnlockedRewardsTitle(TextLabel<Int32, Boolean> value) { }

	[CompilerGenerated]
	private void set_Season(BattlePassSeasonHeaderView value) { }

}

