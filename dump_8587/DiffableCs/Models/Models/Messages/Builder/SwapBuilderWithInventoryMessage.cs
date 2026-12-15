namespace Models.Messages.Builder;

public class SwapBuilderWithInventoryMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _fromInventorySlot; //Field offset: 0x28
	private readonly IPrimitiveData<InventorySlotDescription> _toInventorySlot; //Field offset: 0x30

	public int EntityId
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription FromInventorySlot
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

	public SwapBuilderWithInventoryMessage(int entityId, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot) { }

	public SwapBuilderWithInventoryMessage() { }

	public int get_EntityId() { }

	public InventorySlotDescription get_FromInventorySlot() { }

	public InventorySlotDescription get_ToInventorySlot() { }

	public virtual string get_Type() { }

}

