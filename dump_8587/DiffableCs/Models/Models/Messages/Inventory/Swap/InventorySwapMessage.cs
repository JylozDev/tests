namespace Models.Messages.Inventory.Swap;

public class InventorySwapMessage : Message
{
	private readonly IPrimitiveData<SlotSourceDescription> _fromSource; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySourceSlot; //Field offset: 0x28
	private readonly IPrimitiveData<InventorySlotDescription> _fromInventoryDestinationSlot; //Field offset: 0x30
	private readonly IPrimitiveData<EquipSlotDescription> _fromEquipSlot; //Field offset: 0x38
	private readonly IPrimitiveData<PocketSlotDescription> _fromPocketSlot; //Field offset: 0x40
	private readonly BattleEntityIdData _fromEntityId; //Field offset: 0x48
	private readonly IPrimitiveData<SlotSourceDescription> _toSource; //Field offset: 0x50
	private readonly IPrimitiveData<InventorySlotDescription> _toInventorySourceSlot; //Field offset: 0x58
	private readonly IPrimitiveData<InventorySlotDescription> _toInventoryDestinationSlot; //Field offset: 0x60
	private readonly IPrimitiveData<EquipSlotDescription> _toEquipSlot; //Field offset: 0x68
	private readonly IPrimitiveData<PocketSlotDescription> _toPocketSlot; //Field offset: 0x70
	private readonly BattleEntityIdData _toEntityId; //Field offset: 0x78

	public int FromEntityId
	{
		 get { } //Length: 60
	}

	public EquipSlotDescription FromEquipSlot
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription FromInventoryDestinationSlot
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription FromInventorySourceSlot
	{
		 get { } //Length: 70
	}

	public PocketSlotDescription FromPocketSlot
	{
		 get { } //Length: 70
	}

	public SlotSourceDescription FromSource
	{
		 get { } //Length: 70
	}

	public int ToEntityId
	{
		 get { } //Length: 60
	}

	public EquipSlotDescription ToEquipSlot
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription ToInventoryDestinationSlot
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription ToInventorySourceSlot
	{
		 get { } //Length: 70
	}

	public PocketSlotDescription ToPocketSlot
	{
		 get { } //Length: 70
	}

	public SlotSourceDescription ToSource
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public InventorySwapMessage(SlotSourceDescription fromSource, InventorySlotDescription fromInventorySourceSlot, InventorySlotDescription fromInventoryDestinationSlot, EquipSlotDescription fromEquipSlot, PocketSlotDescription fromPocketSlot, int fromEntityId, SlotSourceDescription toSource, InventorySlotDescription toInventorySourceSlot, InventorySlotDescription toInventoryDestinationSlot, EquipSlotDescription toEquipSlot, PocketSlotDescription toPocketSlot, int toEntityId) { }

	public InventorySwapMessage() { }

	public int get_FromEntityId() { }

	public EquipSlotDescription get_FromEquipSlot() { }

	public InventorySlotDescription get_FromInventoryDestinationSlot() { }

	public InventorySlotDescription get_FromInventorySourceSlot() { }

	public PocketSlotDescription get_FromPocketSlot() { }

	public SlotSourceDescription get_FromSource() { }

	public int get_ToEntityId() { }

	public EquipSlotDescription get_ToEquipSlot() { }

	public InventorySlotDescription get_ToInventoryDestinationSlot() { }

	public InventorySlotDescription get_ToInventorySourceSlot() { }

	public PocketSlotDescription get_ToPocketSlot() { }

	public SlotSourceDescription get_ToSource() { }

	public virtual string get_Type() { }

}

