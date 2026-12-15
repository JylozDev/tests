namespace Models.Models.ThrowableItem;

public class ThrowableItemModel
{
	private readonly IInventoryItemModel _itemInHands; //Field offset: 0x10

	public bool HasValue
	{
		 get { } //Length: 123
	}

	public ThrowableItemDescription Value
	{
		 get { } //Length: 85
	}

	public ThrowableItemModel(IInventoryItemModel itemInHands) { }

	public bool get_HasValue() { }

	public ThrowableItemDescription get_Value() { }

}

