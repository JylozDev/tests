namespace Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;

public class RouletteInventoryDialogView : MonoBehaviour, ITakeAllView
{
	internal enum RouletteTab : int
	{
		CashToChip = 0,
		ChipToCash = 1,
		Inventory = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private List<ChosenTabView`1<RouletteTab>> <NavigationTabs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RouletteTab> <State>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Barter")]
	[SerializeField]
	private RectTransform <RecipeParent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private NoWheelScrollRect <Scroll>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ExchangeButton>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Header("Inventory")]
	[SerializeField]
	private ScrolledCellsUiView <InventoryCellsUiView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <TakeAllButton>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <HasItemsIndicatorView>k__BackingField; //Field offset: 0x58

	public private CompositeButtonView ExchangeButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NewContentIndicatorView HasItemsIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrolledCellsUiView InventoryCellsUiView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<ChosenTabView`1<RouletteTab>> NavigationTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform RecipeParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NoWheelScrollRect Scroll
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RouletteTab> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView TakeAllButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RouletteInventoryDialogView() { }

	[CompilerGenerated]
	public CompositeButtonView get_ExchangeButton() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_HasItemsIndicatorView() { }

	[CompilerGenerated]
	public ScrolledCellsUiView get_InventoryCellsUiView() { }

	[CompilerGenerated]
	public List<ChosenTabView`1<RouletteTab>> get_NavigationTabs() { }

	[CompilerGenerated]
	public RectTransform get_RecipeParent() { }

	[CompilerGenerated]
	public NoWheelScrollRect get_Scroll() { }

	[CompilerGenerated]
	public EnumStateElement<RouletteTab> get_State() { }

	[CompilerGenerated]
	public CompositeButtonView get_TakeAllButton() { }

	[CompilerGenerated]
	private void set_ExchangeButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_HasItemsIndicatorView(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_InventoryCellsUiView(ScrolledCellsUiView value) { }

	[CompilerGenerated]
	private void set_NavigationTabs(List<ChosenTabView`1<RouletteTab>> value) { }

	[CompilerGenerated]
	private void set_RecipeParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_Scroll(NoWheelScrollRect value) { }

	[CompilerGenerated]
	private void set_State(EnumStateElement<RouletteTab> value) { }

	[CompilerGenerated]
	private void set_TakeAllButton(CompositeButtonView value) { }

	public override void SetTakeAllButtonInteractable(bool isInteractable) { }

}

