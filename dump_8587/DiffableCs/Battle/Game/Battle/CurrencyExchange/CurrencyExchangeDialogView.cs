namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogView : MonoBehaviour
{
	internal enum Amount : int
	{
		None = 0,
		NotEnough = 1,
		Enough = 2,
	}

	internal enum Availability : int
	{
		Unavailable = 0,
		Available = 1,
	}

	internal enum GraphTab : int
	{
		Daily = 0,
		FullTime = 1,
	}

	internal enum RateTrend : int
	{
		None = 0,
		Rising = 1,
		Falling = 2,
	}

	internal enum Tab : int
	{
		Buy = 0,
		Sell = 1,
	}

	[CompilerGenerated]
	[Header("Header")]
	[SerializeField]
	private List<ChosenTabView`1<Tab>> <NavigationTabs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <TooltipTransform>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <TooltipButtonView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Header("General")]
	[SerializeField]
	private EnumStateElement<Availability> <AvailabilityState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<Amount> <AmountAvailabilityState>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <WaitUnlockTimer>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Rate Graph")]
	[SerializeField]
	private EnumStateElement<RateTrend> <RateTrendState>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money, Money> <RateText>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Single> <RatePercentageText>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <RateUpdateTimeText>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private List<ChosenTabView`1<GraphTab>> <GraphTabs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private UiGraphView <DailyGraph>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private UiGraphView <AllTimeGraph>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[Header("Amount Input")]
	[SerializeField]
	private InputFieldView <AmountInput>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private InputFieldCultureCurrencyView <AmountInputValue>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <IncreaseAmountButton>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <DecreaseAmountButton>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <AmountHintText>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Header("Info Block")]
	[SerializeField]
	private TextLabel<Money> <BalanceAmountText>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <CostAmountText>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <ProfitAmountText>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Header("Footer")]
	[SerializeField]
	private CompositeButtonView <ConfirmButton>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CloseButton>k__BackingField; //Field offset: 0xD0

	public private UiGraphView AllTimeGraph
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private EnumStateElement<Amount> AmountAvailabilityState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI AmountHintText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InputFieldView AmountInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InputFieldCultureCurrencyView AmountInputValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<Availability> AvailabilityState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money> BalanceAmountText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView CloseButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView ConfirmButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Money> CostAmountText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private UiGraphView DailyGraph
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView DecreaseAmountButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<ChosenTabView`1<GraphTab>> GraphTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView IncreaseAmountButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<ChosenTabView`1<Tab>> NavigationTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money> ProfitAmountText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Single> RatePercentageText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money, Money> RateText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RateTrend> RateTrendState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> RateUpdateTimeText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PointerButtonView TooltipButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform TooltipTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> WaitUnlockTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CurrencyExchangeDialogView() { }

	[CompilerGenerated]
	public UiGraphView get_AllTimeGraph() { }

	[CompilerGenerated]
	public EnumStateElement<Amount> get_AmountAvailabilityState() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_AmountHintText() { }

	[CompilerGenerated]
	public InputFieldView get_AmountInput() { }

	[CompilerGenerated]
	public InputFieldCultureCurrencyView get_AmountInputValue() { }

	[CompilerGenerated]
	public EnumStateElement<Availability> get_AvailabilityState() { }

	[CompilerGenerated]
	public TextLabel<Money> get_BalanceAmountText() { }

	[CompilerGenerated]
	public CompositeButtonView get_CloseButton() { }

	[CompilerGenerated]
	public CompositeButtonView get_ConfirmButton() { }

	[CompilerGenerated]
	public TextLabel<Money> get_CostAmountText() { }

	[CompilerGenerated]
	public UiGraphView get_DailyGraph() { }

	[CompilerGenerated]
	public CompositeButtonView get_DecreaseAmountButton() { }

	[CompilerGenerated]
	public List<ChosenTabView`1<GraphTab>> get_GraphTabs() { }

	[CompilerGenerated]
	public CompositeButtonView get_IncreaseAmountButton() { }

	[CompilerGenerated]
	public List<ChosenTabView`1<Tab>> get_NavigationTabs() { }

	[CompilerGenerated]
	public TextLabel<Money> get_ProfitAmountText() { }

	[CompilerGenerated]
	public TextLabel<Single> get_RatePercentageText() { }

	[CompilerGenerated]
	public TextLabel<Money, Money> get_RateText() { }

	[CompilerGenerated]
	public EnumStateElement<RateTrend> get_RateTrendState() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_RateUpdateTimeText() { }

	[CompilerGenerated]
	public PointerButtonView get_TooltipButtonView() { }

	[CompilerGenerated]
	public RectTransform get_TooltipTransform() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_WaitUnlockTimer() { }

	[CompilerGenerated]
	private void set_AllTimeGraph(UiGraphView value) { }

	[CompilerGenerated]
	private void set_AmountAvailabilityState(EnumStateElement<Amount> value) { }

	[CompilerGenerated]
	private void set_AmountHintText(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_AmountInput(InputFieldView value) { }

	[CompilerGenerated]
	private void set_AmountInputValue(InputFieldCultureCurrencyView value) { }

	[CompilerGenerated]
	private void set_AvailabilityState(EnumStateElement<Availability> value) { }

	[CompilerGenerated]
	private void set_BalanceAmountText(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_CloseButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ConfirmButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_CostAmountText(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_DailyGraph(UiGraphView value) { }

	[CompilerGenerated]
	private void set_DecreaseAmountButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_GraphTabs(List<ChosenTabView`1<GraphTab>> value) { }

	[CompilerGenerated]
	private void set_IncreaseAmountButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_NavigationTabs(List<ChosenTabView`1<Tab>> value) { }

	[CompilerGenerated]
	private void set_ProfitAmountText(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_RatePercentageText(TextLabel<Single> value) { }

	[CompilerGenerated]
	private void set_RateText(TextLabel<Money, Money> value) { }

	[CompilerGenerated]
	private void set_RateTrendState(EnumStateElement<RateTrend> value) { }

	[CompilerGenerated]
	private void set_RateUpdateTimeText(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_TooltipButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_TooltipTransform(RectTransform value) { }

	[CompilerGenerated]
	private void set_WaitUnlockTimer(TextLabel<TimeSpan> value) { }

}

