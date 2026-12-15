namespace Game.Global.BattlePass;

public class BattlePassRewardsPageView : MonoBehaviour
{
	internal enum MainRewardState : int
	{
		Locked = 0,
		Unlocked = 1,
	}

	internal enum PageState : int
	{
		Unlocked = 0,
		Locked = 1,
	}

	internal enum PremiumState : int
	{
		NoPremium = 0,
		Premium = 1,
	}

	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x20
	[SerializeField]
	private LayoutElement _layoutElement; //Field offset: 0x28
	[SerializeField]
	private GameObject _premiumRewards; //Field offset: 0x30
	[SerializeField]
	private GameObject _repeatableReward; //Field offset: 0x38
	[SerializeField]
	private GameObject _mainReward; //Field offset: 0x40
	[SerializeField]
	private EnumStateElement<PremiumState> _premiumState; //Field offset: 0x48
	[SerializeField]
	private EnumStateElement<MainRewardState> _mainRewardState; //Field offset: 0x50
	[SerializeField]
	private Image _mainRewardProgress; //Field offset: 0x58
	[SerializeField]
	private TextLabel<Int32, Int32> _mainRewardProgressCount; //Field offset: 0x60
	[SerializeField]
	private NewContentIndicatorView _mainRewardIndicator; //Field offset: 0x68
	[CompilerGenerated]
	[Header("---Page---")]
	[SerializeField]
	private TextLabel<Int32> <Title>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <Progress>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <Spent>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<PageState> <PageStateValue>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Header("---Rewards---")]
	[SerializeField]
	private RectTransform <FreeRewardsContainer>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RepeatableRewardContainer>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PremiumRewardsContainer>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <MainRewardContainer>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <RepeatableRewardTooltipButton>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <MainRewardTooltipButton>k__BackingField; //Field offset: 0xB8

	public private RectTransform FreeRewardsContainer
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

	public private EnumStateElement<PageState> PageStateValue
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

	public private TextLabel<Int32, Int32> Progress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform RepeatableRewardContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PointerButtonView RepeatableRewardTooltipButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int32, Int32> Spent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private TextLabel<Int32> Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public float Top
	{
		 get { } //Length: 48
	}

	public BattlePassRewardsPageView() { }

	[CompilerGenerated]
	public RectTransform get_FreeRewardsContainer() { }

	[CompilerGenerated]
	public RectTransform get_MainRewardContainer() { }

	[CompilerGenerated]
	public PointerButtonView get_MainRewardTooltipButton() { }

	[CompilerGenerated]
	public EnumStateElement<PageState> get_PageStateValue() { }

	[CompilerGenerated]
	public RectTransform get_PremiumRewardsContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_Progress() { }

	[CompilerGenerated]
	public RectTransform get_RepeatableRewardContainer() { }

	[CompilerGenerated]
	public PointerButtonView get_RepeatableRewardTooltipButton() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_Spent() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_Title() { }

	public float get_Top() { }

	[CompilerGenerated]
	private void set_FreeRewardsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_MainRewardContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_MainRewardTooltipButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_PageStateValue(EnumStateElement<PageState> value) { }

	[CompilerGenerated]
	private void set_PremiumRewardsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_Progress(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_RepeatableRewardContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_RepeatableRewardTooltipButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_Spent(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_Title(TextLabel<Int32> value) { }

	public void SetLastPage(bool isLastPage) { }

	public void SetMainRewardClaimable(bool isClaimable) { }

	public void SetMainRewardProgress(int obtained, int total) { }

	public void SetMainRewardUnlocked(bool isUnlocked) { }

	public void SetMinHeight(float height) { }

	public void SetPremium(bool isPremium) { }

	public void SetRewardsVisible(bool hasFreeRewards, bool hasPremiumRewards) { }

}

