namespace Game.Battle.ClanBattle.ClanProtectingInfo;

public class ClanProtectingInfoDialogView : MonoBehaviour
{
	internal enum BetsPhaseState : int
	{
		Started = 0,
		Cooldown = 1,
	}

	internal enum ButtonState : int
	{
		PlacingBet = 0,
		CancelBet = 1,
		Owned = 2,
	}

	internal enum ConditionState : int
	{
		Satisfied = 0,
		NotSatisfied = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BgClose>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Back>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ClickableButtonWithLoadingView <ConquestButton>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CancelBetButton>k__BackingField; //Field offset: 0x38
	[SerializeField]
	public EnumStateElement<ButtonState> ButtonsState; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <BusinessName>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <TeamsCapacity>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConditionState> <HasClan>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConditionState> <AvailableByRank>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConditionState> <MinBetCondition>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConditionState> <MinMoneyClanCondition>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String> <BenefitsLabel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Timer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<BetsPhaseState> <TimerState>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private ClanInfoProtectorView <ProtectorView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, Money, Money> <MoneyClanText>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private ColorStyleViewDescription <MoneyClanColorStyle>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <ScheduleHintButton>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private ProtectionScheduleTooltipView <ScheduleTooltipView>k__BackingField; //Field offset: 0xB0

	public private EnumStateElement<ConditionState> AvailableByRank
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Back
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String> BenefitsLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView BgClose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent BusinessName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView CancelBetButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickableButtonWithLoadingView ConquestButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ConditionState> HasClan
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ConditionState> MinBetCondition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ConditionState> MinMoneyClanCondition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ColorStyleViewDescription MoneyClanColorStyle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<String, Money, Money> MoneyClanText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanInfoProtectorView ProtectorView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PointerButtonView ScheduleHintButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ProtectionScheduleTooltipView ScheduleTooltipView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int32, Int32> TeamsCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI Timer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private EnumStateElement<BetsPhaseState> TimerState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public ClanProtectingInfoDialogView() { }

	[CompilerGenerated]
	public EnumStateElement<ConditionState> get_AvailableByRank() { }

	[CompilerGenerated]
	public CompositeButtonView get_Back() { }

	[CompilerGenerated]
	public TextLabel<String> get_BenefitsLabel() { }

	[CompilerGenerated]
	public ClickButtonView get_BgClose() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_BusinessName() { }

	[CompilerGenerated]
	public CompositeButtonView get_CancelBetButton() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView get_ConquestButton() { }

	[CompilerGenerated]
	public EnumStateElement<ConditionState> get_HasClan() { }

	[CompilerGenerated]
	public EnumStateElement<ConditionState> get_MinBetCondition() { }

	[CompilerGenerated]
	public EnumStateElement<ConditionState> get_MinMoneyClanCondition() { }

	[CompilerGenerated]
	public ColorStyleViewDescription get_MoneyClanColorStyle() { }

	[CompilerGenerated]
	public TextLabel<String, Money, Money> get_MoneyClanText() { }

	[CompilerGenerated]
	public ClanInfoProtectorView get_ProtectorView() { }

	[CompilerGenerated]
	public PointerButtonView get_ScheduleHintButton() { }

	[CompilerGenerated]
	public ProtectionScheduleTooltipView get_ScheduleTooltipView() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_TeamsCapacity() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_Timer() { }

	[CompilerGenerated]
	public EnumStateElement<BetsPhaseState> get_TimerState() { }

	[CompilerGenerated]
	private void set_AvailableByRank(EnumStateElement<ConditionState> value) { }

	[CompilerGenerated]
	private void set_Back(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_BenefitsLabel(TextLabel<String> value) { }

	[CompilerGenerated]
	private void set_BgClose(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_BusinessName(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_CancelBetButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ConquestButton(ClickableButtonWithLoadingView value) { }

	[CompilerGenerated]
	private void set_HasClan(EnumStateElement<ConditionState> value) { }

	[CompilerGenerated]
	private void set_MinBetCondition(EnumStateElement<ConditionState> value) { }

	[CompilerGenerated]
	private void set_MinMoneyClanCondition(EnumStateElement<ConditionState> value) { }

	[CompilerGenerated]
	private void set_MoneyClanColorStyle(ColorStyleViewDescription value) { }

	[CompilerGenerated]
	private void set_MoneyClanText(TextLabel<String, Money, Money> value) { }

	[CompilerGenerated]
	private void set_ProtectorView(ClanInfoProtectorView value) { }

	[CompilerGenerated]
	private void set_ScheduleHintButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_ScheduleTooltipView(ProtectionScheduleTooltipView value) { }

	[CompilerGenerated]
	private void set_TeamsCapacity(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_Timer(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_TimerState(EnumStateElement<BetsPhaseState> value) { }

}

