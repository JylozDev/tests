namespace Models.Models.PocketSlotModel;

public interface IPocketSlotModel
{

	public PocketSlotDescription Description
	{
		 get { } //Length: 0
	}

	public IInventoryItemModel ItemModel
	{
		 get { } //Length: 0
	}

	public IInventoryStackModel StackModel
	{
		 get { } //Length: 0
	}

	public PocketSlotDescription get_Description() { }

	public IInventoryItemModel get_ItemModel() { }

	public IInventoryStackModel get_StackModel() { }

	public void Set(InventoryItemDescription item, int count) { }

	public void Unset() { }

}

