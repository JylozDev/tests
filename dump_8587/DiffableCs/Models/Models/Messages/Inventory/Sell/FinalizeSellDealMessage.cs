namespace Models.Messages.Inventory.Sell;

public class FinalizeSellDealMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20

	public int BuyerEntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FinalizeSellDealMessage(int entityId) { }

	public FinalizeSellDealMessage() { }

	public int get_BuyerEntityId() { }

	public virtual string get_Type() { }

}

