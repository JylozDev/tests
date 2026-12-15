namespace Models.Messages.Inventory.Sell;

public class InventorySellItemMessage : SellItemMessage
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _slot; //Field offset: 0x28

	public InventorySlotDescription Slot
	{
		 get { } //Length: 70
	}

	public virtual int TraderEntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public InventorySellItemMessage(int entityId, InventorySlotDescription slot) { }

	public InventorySellItemMessage() { }

	public InventorySlotDescription get_Slot() { }

	public virtual int get_TraderEntityId() { }

	public virtual string get_Type() { }

}

