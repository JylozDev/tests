namespace Models.Messages.Inventory;

public class SetInventoryItemCheatMessage : Message
{
	private readonly IPrimitiveData<SlotSourceDescription> _slotSource; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot; //Field offset: 0x28
	private readonly IPrimitiveData<EquipSlotDescription> _equipSlot; //Field offset: 0x30
	private readonly IPrimitiveData<PocketSlotDescription> _pocketSlot; //Field offset: 0x38
	private readonly IPrimitiveData<InventoryItemDescription> _item; //Field offset: 0x40
	private readonly IPrimitiveData<Int32> _count; //Field offset: 0x48
	private readonly IPrimitiveData<Int32> _ammo; //Field offset: 0x50
	private readonly IPrimitiveData<Int32> _durability; //Field offset: 0x58
	private readonly IPrimitiveData<Int32> _cumulativePoints; //Field offset: 0x60
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x68

	public int Ammo
	{
		 get { } //Length: 70
	}

	public int Count
	{
		 get { } //Length: 70
	}

	public int CumulativePoints
	{
		 get { } //Length: 70
	}

	public int Durability
	{
		 get { } //Length: 70
	}

	public int EntityId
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

	public InventoryItemDescription Item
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

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SetInventoryItemCheatMessage(SlotSourceDescription slotSource, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, PocketSlotDescription pocketSlot, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, int entityId) { }

	public SetInventoryItemCheatMessage() { }

	public int get_Ammo() { }

	public int get_Count() { }

	public int get_CumulativePoints() { }

	public int get_Durability() { }

	public int get_EntityId() { }

	public EquipSlotDescription get_EquipSlot() { }

	public InventorySlotDescription get_InventorySlot() { }

	public InventoryItemDescription get_Item() { }

	public PocketSlotDescription get_PocketSlot() { }

	public SlotSourceDescription get_SlotSource() { }

	public virtual string get_Type() { }

}

