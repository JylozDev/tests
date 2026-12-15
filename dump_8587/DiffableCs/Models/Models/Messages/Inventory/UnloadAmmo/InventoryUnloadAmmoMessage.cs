namespace Models.Messages.Inventory.UnloadAmmo;

public class InventoryUnloadAmmoMessage : UnloadAmmoMessage
{
	private readonly IPrimitiveData<InventorySlotDescription> _slot; //Field offset: 0x20

	public InventorySlotDescription Slot
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public InventoryUnloadAmmoMessage(InventorySlotDescription slot) { }

	public InventoryUnloadAmmoMessage() { }

	public InventorySlotDescription get_Slot() { }

	public virtual string get_Type() { }

}

