namespace Models.Messages.Inventory.Unset;

public class FromExternalInventoryUnsetMessage : InventoryUnsetMessage<InventorySlotDescription>
{
	private readonly BattleEntityIdData _entityId; //Field offset: 0x28

	public int EntityId
	{
		 get { } //Length: 60
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FromExternalInventoryUnsetMessage(int entityId, InventorySlotDescription slot) { }

	public FromExternalInventoryUnsetMessage() { }

	private void AddProperties() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

