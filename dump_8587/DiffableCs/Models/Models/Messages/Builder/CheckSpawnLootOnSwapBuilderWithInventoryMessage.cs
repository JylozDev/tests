namespace Models.Messages.Builder;

public class CheckSpawnLootOnSwapBuilderWithInventoryMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot; //Field offset: 0x28

	public int EntityId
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

	public CheckSpawnLootOnSwapBuilderWithInventoryMessage(int entityId, InventorySlotDescription inventorySlot) { }

	public CheckSpawnLootOnSwapBuilderWithInventoryMessage() { }

	public int get_EntityId() { }

	public InventorySlotDescription get_InventorySlot() { }

	public virtual string get_Type() { }

}

