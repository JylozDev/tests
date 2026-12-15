namespace Models.Messages.PlotBuildingDefenseSlot;

public abstract class DefenseBlockSlotInventoryMessage : Message
{
	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x28
	private readonly IPrimitiveData<DefenseBlockModuleSlotDescription> _defenseBlockSlot; //Field offset: 0x30

	public DefenseBlockModuleSlotDescription DefenseBlockSlot
	{
		 get { } //Length: 70
	}

	public int EntityId
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription InventorySlot
	{
		 get { } //Length: 70
	}

	protected DefenseBlockSlotInventoryMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> enum, InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot) { }

	protected DefenseBlockSlotInventoryMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> enum) { }

	public DefenseBlockModuleSlotDescription get_DefenseBlockSlot() { }

	public int get_EntityId() { }

	public InventorySlotDescription get_InventorySlot() { }

}

