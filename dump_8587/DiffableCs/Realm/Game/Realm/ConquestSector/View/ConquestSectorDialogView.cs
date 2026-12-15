namespace Game.Realm.ConquestSector.View;

public class ConquestSectorDialogView : MonoBehaviour
{
	internal enum ButtonState : int
	{
		PlacingBet = 0,
		CancelBet = 1,
		Owned = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Close>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BgClose>k__BackingField; //Field offset: 0x28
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
	private TextLabel<LocalizedString> <SectorName>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <MinBetText>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String> <LaunderingBenefitText>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <TaxBenefitEvent>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <TeamSizeText>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConquestSectorConditionState> <HasClan>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConquestSectorConditionState> <AvailableByRank>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConquestSectorConditionState> <HasConquestNeighbor>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConquestSectorConditionState> <MinBetCondition>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ConquestNeighborConditionContainer>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Timer>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private ClanInfoProtectorView <ProtectorView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConquestSectorBetsPhaseState> <TimerState>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <ScheduleHintButton>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private ProtectionScheduleTooltipView <ScheduleTooltipView>k__BackingField; //Field offset: 0xB8

	public private EnumStateElement<ConquestSectorConditionState> AvailableByRank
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

	public private CompositeButtonView CancelBetButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Close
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

	public private GameObject ConquestNeighborConditionContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<ConquestSectorConditionState> HasClan
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ConquestSectorConditionState> HasConquestNeighbor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private TextLabel<String> LaunderingBenefitText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ConquestSectorConditionState> MinBetCondition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Money> MinBetText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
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

	public private TextLabel<LocalizedString> SectorName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent TaxBenefitEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32, Int32> TeamSizeText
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
		private set { } //Length: 19
	}

	public private EnumStateElement<ConquestSectorBetsPhaseState> TimerState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public ConquestSectorDialogView() { }

	[CompilerGenerated]
	public EnumStateElement<ConquestSectorConditionState> get_AvailableByRank() { }

	[CompilerGenerated]
	public ClickButtonView get_BgClose() { }

	[CompilerGenerated]
	public CompositeButtonView get_CancelBetButton() { }

	[CompilerGenerated]
	public CompositeButtonView get_Close() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView get_ConquestButton() { }

	[CompilerGenerated]
	public GameObject get_ConquestNeighborConditionContainer() { }

	[CompilerGenerated]
	public EnumStateElement<ConquestSectorConditionState> get_HasClan() { }

	[CompilerGenerated]
	public EnumStateElement<ConquestSectorConditionState> get_HasConquestNeighbor() { }

	[CompilerGenerated]
	public TextLabel<String> get_LaunderingBenefitText() { }

	[CompilerGenerated]
	public EnumStateElement<ConquestSectorConditionState> get_MinBetCondition() { }

	[CompilerGenerated]
	public TextLabel<Money> get_MinBetText() { }

	[CompilerGenerated]
	public ClanInfoProtectorView get_ProtectorView() { }

	[CompilerGenerated]
	public PointerButtonView get_ScheduleHintButton() { }

	[CompilerGenerated]
	public ProtectionScheduleTooltipView get_ScheduleTooltipView() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_SectorName() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_TaxBenefitEvent() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_TeamSizeText() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_Timer() { }

	[CompilerGenerated]
	public EnumStateElement<ConquestSectorBetsPhaseState> get_TimerState() { }

	[CompilerGenerated]
	private void set_AvailableByRank(EnumStateElement<ConquestSectorConditionState> value) { }

	[CompilerGenerated]
	private void set_BgClose(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_CancelBetButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Close(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ConquestButton(ClickableButtonWithLoadingView value) { }

	[CompilerGenerated]
	private void set_ConquestNeighborConditionContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_HasClan(EnumStateElement<ConquestSectorConditionState> value) { }

	[CompilerGenerated]
	private void set_HasConquestNeighbor(EnumStateElement<ConquestSectorConditionState> value) { }

	[CompilerGenerated]
	private void set_LaunderingBenefitText(TextLabel<String> value) { }

	[CompilerGenerated]
	private void set_MinBetCondition(EnumStateElement<ConquestSectorConditionState> value) { }

	[CompilerGenerated]
	private void set_MinBetText(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_ProtectorView(ClanInfoProtectorView value) { }

	[CompilerGenerated]
	private void set_ScheduleHintButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_ScheduleTooltipView(ProtectionScheduleTooltipView value) { }

	[CompilerGenerated]
	private void set_SectorName(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_TaxBenefitEvent(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_TeamSizeText(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_Timer(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_TimerState(EnumStateElement<ConquestSectorBetsPhaseState> value) { }

}

