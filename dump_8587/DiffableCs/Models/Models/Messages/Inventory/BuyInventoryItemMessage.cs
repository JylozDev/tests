namespace Models.Messages.Inventory;

public class BuyInventoryItemMessage : Message
{
	private readonly IPrimitiveData<Int32> _traderEntityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _itemIndex; //Field offset: 0x28
	private readonly IPrimitiveData<SlotSourceDescription> _slotSource; //Field offset: 0x30
	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot; //Field offset: 0x38
	private readonly IPrimitiveData<EquipSlotDescription> _equipSlot; //Field offset: 0x40
	private readonly IPrimitiveData<PocketSlotDescription> _pocketSlot; //Field offset: 0x48
	private readonly IPrimitiveData<Int32> _count; //Field offset: 0x50

	public int Count
	{
		 get { } //Length: 70
	}

	public EquipSlotDescription EquipSlot
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription InventorySlot
	{
		 get { } //Length: 70
	}

	public int ItemIndex
	{
		 get { } //Length: 70
	}

	public PocketSlotDescription PocketSlot
	{
		 get { } //Length: 70
	}

	public SlotSourceDescription SlotSource
	{
		 get { } //Length: 70
	}

	public int TraderEntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyInventoryItemMessage(int traderEntityId, int itemIndex, SlotSourceDescription slotSource, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, PocketSlotDescription pocketSlot, int count) { }

	public BuyInventoryItemMessage() { }

	public int get_Count() { }

	public EquipSlotDescription get_EquipSlot() { }

	public InventorySlotDescription get_InventorySlot() { }

	public int get_ItemIndex() { }

	public PocketSlotDescription get_PocketSlot() { }

	public SlotSourceDescription get_SlotSource() { }

	public int get_TraderEntityId() { }

	public virtual string get_Type() { }

}

