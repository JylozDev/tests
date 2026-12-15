namespace Models.Models.InventoryItemModel;

public interface IInventoryItemModel
{

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public InventoryItemDescription Value
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsEmpty() { }

	public InventoryItemDescription get_Value() { }

	public void set_Value(InventoryItemDescription value) { }

}

