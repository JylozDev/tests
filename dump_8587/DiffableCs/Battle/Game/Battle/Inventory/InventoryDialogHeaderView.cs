namespace Game.Battle.Inventory;

public class InventoryDialogHeaderView : MonoBehaviour
{
	[Header("---Main Container Content---")]
	[SerializeField]
	private LocalizeStringEvent _mainHeader; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private MinSecTimerView <Timer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <TotalCost>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <TooltipButtonView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <TooltipParent>k__BackingField; //Field offset: 0x40
	[Header("---Additional Container Content---")]
	[SerializeField]
	private LocalizeStringEvent _additionalHeader; //Field offset: 0x48

	public private MinSecTimerView Timer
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

	public private RectTransform TooltipParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money> TotalCost
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InventoryDialogHeaderView() { }

	[CompilerGenerated]
	public MinSecTimerView get_Timer() { }

	[CompilerGenerated]
	public PointerButtonView get_TooltipButtonView() { }

	[CompilerGenerated]
	public RectTransform get_TooltipParent() { }

	[CompilerGenerated]
	public TextLabel<Money> get_TotalCost() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_Timer(MinSecTimerView value) { }

	[CompilerGenerated]
	private void set_TooltipButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_TooltipParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_TotalCost(TextLabel<Money> value) { }

	public void SetAdditionalHeader(LocalizedString additionalHeader) { }

	public void SetHeader(LocalizedString mainHeader) { }

}

