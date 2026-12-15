namespace Game.Battle.Inventory.Pages;

public sealed class ItemInventoryPaginatorModel : InventoryPaginatorModel
{
	private readonly InventoryPagesModel _pagesModel; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Int32[] <PagesEntitiesIds>k__BackingField; //Field offset: 0x28

	public virtual bool IsEmpty
	{
		 get { } //Length: 29
	}

	public Int32[] PagesEntitiesIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ItemInventoryPaginatorModel(InventoryPagesModel pagesModel, Int32[] pagesEntitiesIds) { }

	public virtual bool get_IsEmpty() { }

	[CompilerGenerated]
	public Int32[] get_PagesEntitiesIds() { }

	public IInventoryModel GetPageModel(int pageIndex) { }

	public bool TryGetCurrentPage(out IInventoryModel inventoryModel, out int entityId) { }

}

