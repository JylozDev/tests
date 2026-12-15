namespace Game.Battle.PlotLoot.Dialog;

public class PlotLootDialogModel
{
	[CompilerGenerated]
	private PlotLootTab <CurrentTab>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ItemInventoryPaginatorModel <ItemPaginatorModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CargoInventoryPaginatorModel <CargoPaginatorModel>k__BackingField; //Field offset: 0x20
	private readonly Dictionary<PlotLootTab, Int32> _tabItemCounts; //Field offset: 0x28

	public CargoInventoryPaginatorModel CargoPaginatorModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private PlotLootTab CurrentTab
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsTakeAllAvailable
	{
		 get { } //Length: 50
	}

	public ItemInventoryPaginatorModel ItemPaginatorModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotLootDialogModel(InventoryPagesModel inventoryPagesModel, CargoInventoryPagesModel cargoInventoryPagesModel, Int32[] pagesEntitiesIds) { }

	[CompilerGenerated]
	public CargoInventoryPaginatorModel get_CargoPaginatorModel() { }

	[CompilerGenerated]
	public PlotLootTab get_CurrentTab() { }

	public bool get_IsTakeAllAvailable() { }

	[CompilerGenerated]
	public ItemInventoryPaginatorModel get_ItemPaginatorModel() { }

	public int GetCount(PlotLootTab tab) { }

	[CompilerGenerated]
	private void set_CurrentTab(PlotLootTab value) { }

	public void SetCount(PlotLootTab tab, int count) { }

	public void SetTab(PlotLootTab currentTab) { }

}

