namespace System.Transactions;

public class TransactionEventArgs : EventArgs
{
	private Transaction transaction; //Field offset: 0x10

	public TransactionEventArgs() { }

	internal TransactionEventArgs(Transaction transaction) { }

}

