namespace Game.Battle.Buyer;

public class BuyerDialogUpdaterView : MonoBehaviour
{
	internal enum BonusState : int
	{
		Active = 0,
		None = 1,
	}

	internal enum ViewState : int
	{
		Buyer = 0,
		HangarWithoutBonus = 1,
		HangarWithBonus = 2,
	}

	[CompilerGenerated]
	[Header("Header")]
	[SerializeField]
	private PointerButtonView <TotalWorkbenchInfoButton>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private Image _bonusProgressImage; //Field offset: 0x28
	[SerializeField]
	private Animation _levelUpBonusAnimation; //Field offset: 0x30
	[SerializeField]
	private AnimationEventReceiver _levelUpBonusAnimationEventReceiver; //Field offset: 0x38
	[CompilerGenerated]
	[Header("Bonus")]
	[SerializeField]
	private TextLabel<Int32> <BonusPercent>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private EnumStateElement<BonusState> _bonusPanelView; //Field offset: 0x48
	[SerializeField]
	private EnumStateElement<BonusState> _bonusPercentView; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <BonusPercentIncome>k__BackingField; //Field offset: 0x58
	[SerializeField]
	private EnumStateElement<BonusState> _bonusPercentIncomeView; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <DirtyBonusCashLabel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Header("Money Income")]
	[SerializeField]
	private TextLabel<Money> <DirtyCashLabel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <DirtySumCashLabel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private EnumStateElement<ViewState> <RootView>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private ScrolledCellsUiView <InventoryCells>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <SubmitButton>k__BackingField; //Field offset: 0x90
	private Action _levelChangeCallback; //Field offset: 0x98

	public private TextLabel<Int32> BonusPercent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> BonusPercentIncome
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money> DirtyBonusCashLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money> DirtyCashLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money> DirtySumCashLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrolledCellsUiView InventoryCells
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<ViewState> RootView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private ButtonView SubmitButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PointerButtonView TotalWorkbenchInfoButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BuyerDialogUpdaterView() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_BonusPercent() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_BonusPercentIncome() { }

	[CompilerGenerated]
	public TextLabel<Money> get_DirtyBonusCashLabel() { }

	[CompilerGenerated]
	public TextLabel<Money> get_DirtyCashLabel() { }

	[CompilerGenerated]
	public TextLabel<Money> get_DirtySumCashLabel() { }

	[CompilerGenerated]
	public ScrolledCellsUiView get_InventoryCells() { }

	[CompilerGenerated]
	public EnumStateElement<ViewState> get_RootView() { }

	[CompilerGenerated]
	public ButtonView get_SubmitButton() { }

	[CompilerGenerated]
	public PointerButtonView get_TotalWorkbenchInfoButton() { }

	public void LevelUp(Action levelChangeCallback) { }

	private void LevelUpBonusAnimationEventReceiverEventHandler() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_BonusPercent(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_BonusPercentIncome(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_DirtyBonusCashLabel(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_DirtyCashLabel(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_DirtySumCashLabel(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_InventoryCells(ScrolledCellsUiView value) { }

	[CompilerGenerated]
	private void set_RootView(EnumStateElement<ViewState> value) { }

	[CompilerGenerated]
	private void set_SubmitButton(ButtonView value) { }

	[CompilerGenerated]
	private void set_TotalWorkbenchInfoButton(PointerButtonView value) { }

	public void SetBonusState(BonusState state) { }

	public void SetProgress(float value) { }

	public void SetVisibleBonusPanel(bool isVisible) { }

}

