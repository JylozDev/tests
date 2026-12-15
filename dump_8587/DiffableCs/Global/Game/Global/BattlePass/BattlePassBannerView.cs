namespace Game.Global.BattlePass;

public class BattlePassBannerView : MonoBehaviour
{
	internal enum BackgroundState : int
	{
		Default = 0,
		Blur = 1,
	}

	internal enum MainRewardState : int
	{
		Locked = 0,
		Unlocked = 1,
	}

	internal enum PremiumState : int
	{
		NoPremium = 0,
		Premium = 1,
	}

	internal enum TimerState : int
	{
		Normal = 0,
		ExpiringSoon = 1,
	}

	[SerializeField]
	private GameObject _content; //Field offset: 0x20
	[SerializeField]
	private GameObject _newSeasonSoon; //Field offset: 0x28
	[SerializeField]
	private Image _mainRewardProgress; //Field offset: 0x30
	[SerializeField]
	private TextLabel<Int32, Int32> _mainRewardProgressCount; //Field offset: 0x38
	[SerializeField]
	private EnumStateElement<MainRewardState> _mainRewardState; //Field offset: 0x40
	[SerializeField]
	private Image _art; //Field offset: 0x48
	[SerializeField]
	private LoadingView _artLoading; //Field offset: 0x50
	[SerializeField]
	private EnumStateElement<BackgroundState> _background; //Field offset: 0x58
	[SerializeField]
	private EnumStateElement<PremiumState> _premiumState; //Field offset: 0x60
	[SerializeField]
	private NewContentIndicatorView _mainRewardIndicator; //Field offset: 0x68
	[CompilerGenerated]
	[Header("---Season---")]
	[SerializeField]
	private TextLabel<TimeSpan> <Timer>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<TimerState> <TimerStateValue>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <Title>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <Description>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <GoButton>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <GoButtonIndicator>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[Header("---Rewards---")]
	[SerializeField]
	private PointerButtonView <MainRewardTooltipButton>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <MainRewardContainer>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <FreeRewardsContainer>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PremiumRewardsContainer>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <BuyPremiumButton>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <BuyPremiumPlusButton>k__BackingField; //Field offset: 0xC8

	public private CompositeButtonView BuyPremiumButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView BuyPremiumPlusButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<LocalizedString> Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RectTransform FreeRewardsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView GoButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private NewContentIndicatorView GoButtonIndicator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RectTransform MainRewardContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PointerButtonView MainRewardTooltipButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RectTransform PremiumRewardsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<TimeSpan> Timer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<TimerState> TimerStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<LocalizedString> Title
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public BattlePassBannerView() { }

	[CompilerGenerated]
	public CompositeButtonView get_BuyPremiumButton() { }

	[CompilerGenerated]
	public CompositeButtonView get_BuyPremiumPlusButton() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_Description() { }

	[CompilerGenerated]
	public RectTransform get_FreeRewardsContainer() { }

	[CompilerGenerated]
	public CompositeButtonView get_GoButton() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_GoButtonIndicator() { }

	[CompilerGenerated]
	public RectTransform get_MainRewardContainer() { }

	[CompilerGenerated]
	public PointerButtonView get_MainRewardTooltipButton() { }

	[CompilerGenerated]
	public RectTransform get_PremiumRewardsContainer() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_Timer() { }

	[CompilerGenerated]
	public EnumStateElement<TimerState> get_TimerStateValue() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_Title() { }

	[CompilerGenerated]
	private void set_BuyPremiumButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_BuyPremiumPlusButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Description(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_FreeRewardsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_GoButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_GoButtonIndicator(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_MainRewardContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_MainRewardTooltipButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_PremiumRewardsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_Timer(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_TimerStateValue(EnumStateElement<TimerState> value) { }

	[CompilerGenerated]
	private void set_Title(TextLabel<LocalizedString> value) { }

	public void SetArt(Sprite sprite) { }

	public void SetArtLoading(bool isLoading) { }

	public void SetBlurBackground(bool isBlur) { }

	public void SetMainRewardClaimable(bool isClaimable) { }

	public void SetMainRewardProgress(int obtained, int total) { }

	public void SetMainRewardUnlocked(bool isUnlocked) { }

	public void SetPremium(bool isPremium) { }

	public void SetSeasonActive(bool isActive) { }

}

