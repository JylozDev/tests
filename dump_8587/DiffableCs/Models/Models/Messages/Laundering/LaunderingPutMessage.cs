namespace Models.Messages.Laundering;

public class LaunderingPutMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _slot; //Field offset: 0x28

	public int EntityId
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription Slot
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public LaunderingPutMessage(int entityId, InventorySlotDescription slot) { }

	public LaunderingPutMessage() { }

	public int get_EntityId() { }

	public InventorySlotDescription get_Slot() { }

	public virtual string get_Type() { }

}

