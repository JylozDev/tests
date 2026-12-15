namespace Models.ClientNotification.ClientNotificationData;

public class LootInfoItemData : CompositeData
{
	private readonly IPrimitiveData<InventoryItemDescription> _item; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x28
	private readonly IPrimitiveData<Boolean> _isLost; //Field offset: 0x30

	public int Amount
	{
		 get { } //Length: 70
	}

	public bool IsLost
	{
		 get { } //Length: 70
	}

	public InventoryItemDescription Item
	{
		 get { } //Length: 70
	}

	public LootInfoItemData() { }

	public int get_Amount() { }

	public bool get_IsLost() { }

	public InventoryItemDescription get_Item() { }

	public void Set(InventoryItemDescription item, int amount, bool isLost) { }

}

