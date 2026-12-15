namespace Models.Messages.Vehicle.Car;

public class SwapInventoryWithCarUpgradesMessage : Message
{
	private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot; //Field offset: 0x28
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x30
	private readonly IPrimitiveData<Int32> _upgradeType; //Field offset: 0x38
	private readonly IPrimitiveData<Int32> _slotIndex; //Field offset: 0x40

	public int EntityId
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription FromInventorySlot
	{
		 get { } //Length: 70
	}

	public int SlotIndex
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription ToInventorySlot
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CarUpgradeType UpgradeType
	{
		 get { } //Length: 70
	}

	public SwapInventoryWithCarUpgradesMessage(InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot, int entityId, CarUpgradeType upgradeType, int slotIndex) { }

	public SwapInventoryWithCarUpgradesMessage() { }

	public int get_EntityId() { }

	public InventorySlotDescription get_FromInventorySlot() { }

	public int get_SlotIndex() { }

	public InventorySlotDescription get_ToInventorySlot() { }

	public virtual string get_Type() { }

	public CarUpgradeType get_UpgradeType() { }

}

