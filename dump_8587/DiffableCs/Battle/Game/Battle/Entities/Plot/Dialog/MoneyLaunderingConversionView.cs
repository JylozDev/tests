namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingConversionView
{
	private enum DirtyMoneyPanelEnum : int
	{
		HaveMoney = 0,
		Empty = 1,
	}

	private enum MaxDirtyCashEnum : int
	{
		NotMax = 0,
		Max = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private GameObject <ConversationNowObject>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private DropAreaView <MoneyDrop>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private DragShadowView <DropShadowView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <StartConversionButton>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <StopConversionButton>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private TextLabel<Money> _dirtyCashLabel; //Field offset: 0x38
	[SerializeField]
	private SlicedFilledImage _progressBar; //Field offset: 0x40
	[SerializeField]
	private TextLabel<String> _timerLabel; //Field offset: 0x48
	[SerializeField]
	private EnumStateElement<MaxDirtyCashEnum> _maxDirtyCashState; //Field offset: 0x50
	[SerializeField]
	private EnumStateElement<DirtyMoneyPanelEnum> _dirtyMoneyPanel; //Field offset: 0x58

	public GameObject ConversationNowObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private DragShadowView DropShadowView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private DropAreaView MoneyDrop
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView StartConversionButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView StopConversionButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MoneyLaunderingConversionView() { }

	[CompilerGenerated]
	public GameObject get_ConversationNowObject() { }

	[CompilerGenerated]
	public DragShadowView get_DropShadowView() { }

	[CompilerGenerated]
	public DropAreaView get_MoneyDrop() { }

	[CompilerGenerated]
	public CompositeButtonView get_StartConversionButton() { }

	[CompilerGenerated]
	public CompositeButtonView get_StopConversionButton() { }

	[CompilerGenerated]
	public void set_ConversationNowObject(GameObject value) { }

	[CompilerGenerated]
	private void set_DropShadowView(DragShadowView value) { }

	[CompilerGenerated]
	private void set_MoneyDrop(DropAreaView value) { }

	[CompilerGenerated]
	private void set_StartConversionButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_StopConversionButton(CompositeButtonView value) { }

	public void SetDirtyAmount(int amount, int maxAmount) { }

	public void SetLaunderingStepProgress(float progress) { }

	public void SetTimer(string text) { }

}

