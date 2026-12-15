namespace Models.Messages.Inventory.Unset;

public class FromEquipUnsetMessage : InventoryUnsetMessage<EquipSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromEquipUnsetMessage(EquipSlotDescription slot) { }

	public FromEquipUnsetMessage() { }

	public virtual string get_Type() { }

}

