namespace Game.Battle.Inventory;

public interface IItemSlotModel
{

	public InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 0
	}

	public IInventoryItemModel InventoryItemModel
	{
		 get { } //Length: 0
	}

	public InventoryItemDescription get_InventoryItemDescription() { }

	public IInventoryItemModel get_InventoryItemModel() { }

}

