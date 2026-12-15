namespace Models.Messages.Inventory;

public class CheatFillExternalInventoryMessage : Message
{
	private readonly IPrimitiveData<Int32> _externalInventoryEntityId; //Field offset: 0x20
	private readonly IPrimitiveData<InventoryItemDescription> _item; //Field offset: 0x28

	public int ExternalInventoryEntityId
	{
		 get { } //Length: 70
	}

	public InventoryItemDescription Item
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatFillExternalInventoryMessage(int externalInventoryEntityId, InventoryItemDescription item) { }

	public CheatFillExternalInventoryMessage() { }

	public int get_ExternalInventoryEntityId() { }

	public InventoryItemDescription get_Item() { }

	public virtual string get_Type() { }

}

