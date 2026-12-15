namespace Models.Messages.Builder;

public class FromBuilderToInventoryMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<InventorySlotDescription> _slot; //Field offset: 0x28

	public int EntityId
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription InventorySlotDescription
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromBuilderToInventoryMessage(int entityId, InventorySlotDescription slot) { }

	public FromBuilderToInventoryMessage() { }

	public int get_EntityId() { }

	public InventorySlotDescription get_InventorySlotDescription() { }

	public virtual string get_Type() { }

}

