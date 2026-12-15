namespace Game.Battle.PlotLoot.Dialog.View;

public abstract class PlotLootDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[Header("Tabs")]
	[SerializeField]
	private List<ChosenTabView`1<PlotLootTab>> <NavigationTabs>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private StateGroup _tabsStateGroup; //Field offset: 0x28
	[SerializeField]
	private TextLabel<Int32> _itemsCountLabel; //Field offset: 0x30
	[SerializeField]
	private TextLabel<Int32> _cargosCountLabel; //Field offset: 0x38
	[CompilerGenerated]
	[Header("Information")]
	[SerializeField]
	private InventoryDialogHeaderView <Header>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PaginatorView <Paginator>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ScrolledCellsUiView <InventoryCellsView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private CargoInventoryTabView <CargoCellsView>k__BackingField; //Field offset: 0x58

	public private CargoInventoryTabView CargoCellsView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryDialogHeaderView Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrolledCellsUiView InventoryCellsView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<ChosenTabView`1<PlotLootTab>> NavigationTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaginatorView Paginator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected PlotLootDialogView() { }

	[CompilerGenerated]
	public CargoInventoryTabView get_CargoCellsView() { }

	[CompilerGenerated]
	public InventoryDialogHeaderView get_Header() { }

	[CompilerGenerated]
	public ScrolledCellsUiView get_InventoryCellsView() { }

	[CompilerGenerated]
	public List<ChosenTabView`1<PlotLootTab>> get_NavigationTabs() { }

	[CompilerGenerated]
	public PaginatorView get_Paginator() { }

	[CompilerGenerated]
	private void set_CargoCellsView(CargoInventoryTabView value) { }

	[CompilerGenerated]
	private void set_Header(InventoryDialogHeaderView value) { }

	[CompilerGenerated]
	private void set_InventoryCellsView(ScrolledCellsUiView value) { }

	[CompilerGenerated]
	private void set_NavigationTabs(List<ChosenTabView`1<PlotLootTab>> value) { }

	[CompilerGenerated]
	private void set_Paginator(PaginatorView value) { }

	public void SetLootCount(PlotLootTab lootTab, int count) { }

	public void SetTab(PlotLootTab tab) { }

}

