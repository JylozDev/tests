namespace Models.Messages.Inventory.Sell;

public class EquipSellItemMessage : SellItemMessage
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<EquipSlotDescription> _slot; //Field offset: 0x28

	public EquipSlotDescription Slot
	{
		 get { } //Length: 70
	}

	public virtual int TraderEntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public EquipSellItemMessage(int entityId, EquipSlotDescription slot) { }

	public EquipSellItemMessage() { }

	public EquipSlotDescription get_Slot() { }

	public virtual int get_TraderEntityId() { }

	public virtual string get_Type() { }

}

