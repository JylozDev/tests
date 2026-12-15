namespace Models.Messages.Inventory.Sell;

public class PocketSellItemMessage : SellItemMessage
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<PocketSlotDescription> _slot; //Field offset: 0x28

	public PocketSlotDescription Slot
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

	public PocketSellItemMessage(int entityId, PocketSlotDescription slot) { }

	public PocketSellItemMessage() { }

	public PocketSlotDescription get_Slot() { }

	public virtual int get_TraderEntityId() { }

	public virtual string get_Type() { }

}

