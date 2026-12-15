namespace Models.Messages.Inventory.Unset;

public class FromPocketUnsetMessage : InventoryUnsetMessage<PocketSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromPocketUnsetMessage(PocketSlotDescription slot) { }

	public FromPocketUnsetMessage() { }

	public virtual string get_Type() { }

}

