namespace Models.Messages.Transaction;

public class RemoveUsedTransactionMessage : Message
{
	private readonly IPrimitiveData<String> _orderId; //Field offset: 0x20

	public string OrderId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public RemoveUsedTransactionMessage(string orderId) { }

	public RemoveUsedTransactionMessage() { }

	public string get_OrderId() { }

	public virtual string get_Type() { }

}

