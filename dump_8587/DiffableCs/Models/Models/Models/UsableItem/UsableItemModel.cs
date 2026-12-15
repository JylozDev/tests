namespace Models.Models.UsableItem;

public class UsableItemModel
{
	private readonly IInventoryItemModel _itemInHands; //Field offset: 0x10

	public bool HasValue
	{
		 get { } //Length: 123
	}

	public UsableItemDescription Value
	{
		 get { } //Length: 85
	}

	public UsableItemModel(IInventoryItemModel itemInHands) { }

	public bool get_HasValue() { }

	public UsableItemDescription get_Value() { }

}

