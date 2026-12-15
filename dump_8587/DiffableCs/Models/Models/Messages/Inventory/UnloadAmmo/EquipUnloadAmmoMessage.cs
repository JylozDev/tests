namespace Models.Messages.Inventory.UnloadAmmo;

public class EquipUnloadAmmoMessage : UnloadAmmoMessage
{
	private readonly IPrimitiveData<EquipSlotDescription> _slot; //Field offset: 0x20

	public EquipSlotDescription Slot
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public EquipUnloadAmmoMessage(EquipSlotDescription slot) { }

	public EquipUnloadAmmoMessage() { }

	public EquipSlotDescription get_Slot() { }

	public virtual string get_Type() { }

}

