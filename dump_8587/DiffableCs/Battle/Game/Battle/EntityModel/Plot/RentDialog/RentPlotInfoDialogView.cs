namespace Game.Battle.EntityModel.Plot.RentDialog;

public class RentPlotInfoDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Close>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BgClose>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ClickableButtonWithLoadingView <SubmitButton>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private TextLabel<String> _settlementName; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ConditionDescriptionView[] <ConditionDescriptions>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ConditionItemView[] <ConditionItems>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private EnumStateElement<ButtonWithTimerType> _buttonState; //Field offset: 0x50
	[SerializeField]
	private TextMeshProUGUI _timer; //Field offset: 0x58
	[SerializeField]
	private StateElementBase _rentLocalMovingState; //Field offset: 0x60
	private TimeSpan _oldTime; //Field offset: 0x68

	public private ClickButtonView BgClose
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

	public private ConditionDescriptionView[] ConditionDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ConditionItemView[] ConditionItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickableButtonWithLoadingView SubmitButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RentPlotInfoDialogView() { }

	[CompilerGenerated]
	public ClickButtonView get_BgClose() { }

	[CompilerGenerated]
	public CompositeButtonView get_Close() { }

	[CompilerGenerated]
	public ConditionDescriptionView[] get_ConditionDescriptions() { }

	[CompilerGenerated]
	public ConditionItemView[] get_ConditionItems() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView get_SubmitButton() { }

	[CompilerGenerated]
	private void set_BgClose(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Close(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ConditionDescriptions(ConditionDescriptionView[] value) { }

	[CompilerGenerated]
	private void set_ConditionItems(ConditionItemView[] value) { }

	[CompilerGenerated]
	private void set_SubmitButton(ClickableButtonWithLoadingView value) { }

	public void SetRentState(bool isLocalMoving, bool isSettlementOwner) { }

	public void SetSettlementName(string name) { }

	public void SetSubmitStatus(ButtonWithTimerType state) { }

	public void SetTime(TimeSpan time) { }

}

