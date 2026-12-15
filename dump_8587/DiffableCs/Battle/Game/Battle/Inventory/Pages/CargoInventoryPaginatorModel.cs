namespace Game.Battle.Inventory.Pages;

public sealed class CargoInventoryPaginatorModel : InventoryPaginatorModel
{
	private readonly CargoInventoryPagesModel _pagesModel; //Field offset: 0x20

	public CargoInventoryModel CurrentPageModel
	{
		 get { } //Length: 36
	}

	public virtual bool IsEmpty
	{
		 get { } //Length: 29
	}

	public CargoInventoryPaginatorModel(CargoInventoryPagesModel pagesModel) { }

	public CargoInventoryModel get_CurrentPageModel() { }

	public virtual bool get_IsEmpty() { }

	public CargoInventoryModel GetPageModel(int pageIndex) { }

}

