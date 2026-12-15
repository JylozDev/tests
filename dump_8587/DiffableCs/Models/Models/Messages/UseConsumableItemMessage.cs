namespace Models.Messages;

public class UseConsumableItemMessage : Message
{
	private readonly IPrimitiveData<Int32> _inventoryEntityId; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot; //Field offset: 0x28

	public int InventoryEntityId
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription InventorySlot
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UseConsumableItemMessage() { }

	public UseConsumableItemMessage(int inventoryEntityId, InventorySlotDescription inventorySlot) { }

	public int get_InventoryEntityId() { }

	public InventorySlotDescription get_InventorySlot() { }

	public virtual string get_Type() { }

}

