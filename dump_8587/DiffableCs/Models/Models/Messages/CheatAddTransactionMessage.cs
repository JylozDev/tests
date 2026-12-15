namespace Models.Messages;

public class CheatAddTransactionMessage : Message
{
	private readonly IPrimitiveData<TransactionDescription> _transaction; //Field offset: 0x20

	public TransactionDescription Transaction
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatAddTransactionMessage(TransactionDescription transaction) { }

	public CheatAddTransactionMessage() { }

	public TransactionDescription get_Transaction() { }

	public virtual string get_Type() { }

}

