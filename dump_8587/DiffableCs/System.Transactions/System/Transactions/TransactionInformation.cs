namespace System.Transactions;

public class TransactionInformation
{
	private TransactionStatus status; //Field offset: 0x10

	public internal TransactionStatus Status
	{
		 get { } //Length: 95
		internal set { } //Length: 4
	}

	public TransactionStatus get_Status() { }

	internal void set_Status(TransactionStatus value) { }

}

