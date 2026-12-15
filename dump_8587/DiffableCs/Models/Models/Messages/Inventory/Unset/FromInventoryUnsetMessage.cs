namespace Models.Messages.Inventory.Unset;

public class FromInventoryUnsetMessage : InventoryUnsetMessage<InventorySlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromInventoryUnsetMessage(InventorySlotDescription slot) { }

	public FromInventoryUnsetMessage() { }

	public virtual string get_Type() { }

}

