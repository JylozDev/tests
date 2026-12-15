namespace Game.Global.BattlePass;

public class BattlePassRewardsView : MonoBehaviour
{
	internal enum PriceState : int
	{
		Normal = 0,
		Disabled = 1,
		NotEnough = 2,
	}

	[SerializeField]
	private RectTransform _scrollViewport; //Field offset: 0x20
	[SerializeField]
	private GameObject _claimLock; //Field offset: 0x28
	[SerializeField]
	private GameObject _buyLock; //Field offset: 0x30
	[SerializeField]
	private GameObject _restrictionPlate; //Field offset: 0x38
	[SerializeField]
	private GameObject _obtainedPlate; //Field offset: 0x40
	[SerializeField]
	private TextLabel<LocalizedString> _buyPremiumLabel; //Field offset: 0x48
	[SerializeField]
	private Text _buyPremiumText; //Field offset: 0x50
	[SerializeField]
	private Text _buyPremiumPlusText; //Field offset: 0x58
	[CompilerGenerated]
	[Header("---Season---")]
	[SerializeField]
	private BattlePassSeasonHeaderView <Season>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("---Pages---")]
	[SerializeField]
	private RectTransform <PagesContainer>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PageIndicatorsContainer>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private ScrollWheelView <ScrollWheel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private SwipeView <Swipe>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[Header("---Selected reward---")]
	[SerializeField]
	private EnumStateElement<RarityItem> <Rarity>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <RewardName>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <RewardDescription>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<SkinCenterCosmeticPlateState> <CosmeticPlate>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <CosmeticTooltipButton>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <BuyButton>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <BuyPrice>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<PriceState> <BuyPriceStateValue>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BuyInactiveButton>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <SkinCenterButton>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ClaimButton>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ClaimInactiveButton>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <BuyPremiumButton>k__BackingField; //Field offset: 0xE8

	public private CompositeButtonView BuyButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView BuyInactiveButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView BuyPremiumButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Money> BuyPrice
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<PriceState> BuyPriceStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView ClaimButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClickButtonView ClaimInactiveButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<SkinCenterCosmeticPlateState> CosmeticPlate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PointerButtonView CosmeticTooltipButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public float MaxScrollPosition
	{
		 get { } //Length: 142
	}

	public private RectTransform PageIndicatorsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform PagesContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RarityItem> Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<LocalizedString> RewardDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<LocalizedString> RewardName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public float ScrollPosition
	{
		 get { } //Length: 41
	}

	public private ScrollWheelView ScrollWheel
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

	public private CompositeButtonView SkinCenterButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SwipeView Swipe
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public float ViewportHeight
	{
		 get { } //Length: 118
	}

	public BattlePassRewardsView() { }

	[CompilerGenerated]
	public CompositeButtonView get_BuyButton() { }

	[CompilerGenerated]
	public ClickButtonView get_BuyInactiveButton() { }

	[CompilerGenerated]
	public CompositeButtonView get_BuyPremiumButton() { }

	[CompilerGenerated]
	public TextLabel<Money> get_BuyPrice() { }

	[CompilerGenerated]
	public EnumStateElement<PriceState> get_BuyPriceStateValue() { }

	[CompilerGenerated]
	public CompositeButtonView get_ClaimButton() { }

	[CompilerGenerated]
	public ClickButtonView get_ClaimInactiveButton() { }

	[CompilerGenerated]
	public EnumStateElement<SkinCenterCosmeticPlateState> get_CosmeticPlate() { }

	[CompilerGenerated]
	public PointerButtonView get_CosmeticTooltipButton() { }

	public float get_MaxScrollPosition() { }

	[CompilerGenerated]
	public RectTransform get_PageIndicatorsContainer() { }

	[CompilerGenerated]
	public RectTransform get_PagesContainer() { }

	[CompilerGenerated]
	public EnumStateElement<RarityItem> get_Rarity() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_RewardDescription() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_RewardName() { }

	public float get_ScrollPosition() { }

	[CompilerGenerated]
	public ScrollWheelView get_ScrollWheel() { }

	[CompilerGenerated]
	public BattlePassSeasonHeaderView get_Season() { }

	[CompilerGenerated]
	public CompositeButtonView get_SkinCenterButton() { }

	[CompilerGenerated]
	public SwipeView get_Swipe() { }

	public float get_ViewportHeight() { }

	public void RebuildPagesLayout() { }

	[CompilerGenerated]
	private void set_BuyButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_BuyInactiveButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_BuyPremiumButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_BuyPrice(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_BuyPriceStateValue(EnumStateElement<PriceState> value) { }

	[CompilerGenerated]
	private void set_ClaimButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ClaimInactiveButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_CosmeticPlate(EnumStateElement<SkinCenterCosmeticPlateState> value) { }

	[CompilerGenerated]
	private void set_CosmeticTooltipButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_PageIndicatorsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_PagesContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_Rarity(EnumStateElement<RarityItem> value) { }

	[CompilerGenerated]
	private void set_RewardDescription(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_RewardName(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_ScrollWheel(ScrollWheelView value) { }

	[CompilerGenerated]
	private void set_Season(BattlePassSeasonHeaderView value) { }

	[CompilerGenerated]
	private void set_SkinCenterButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Swipe(SwipeView value) { }

	public void SetBuyAvailable(bool isAvailable, bool isLocked) { }

	public void SetBuyPremiumPlus(bool isPremiumPlus) { }

	public void SetClaimAvailable(bool isAvailable, bool isLocked) { }

	public void SetObtainedPlate(bool isVisible) { }

	public void SetRestricted(bool isRestricted) { }

	public void SetScrollPosition(float position) { }

}

