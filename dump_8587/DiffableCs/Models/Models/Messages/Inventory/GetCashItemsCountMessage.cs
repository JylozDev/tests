namespace Models.Messages.Inventory;

public class GetCashItemsCountMessage : Message
{
	private readonly IPrimitiveData<Int32> _traderEntityId; //Field offset: 0x20

	public int TraderEntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GetCashItemsCountMessage(int traderEntityId) { }

	public GetCashItemsCountMessage() { }

	public int get_TraderEntityId() { }

	public virtual string get_Type() { }

}

