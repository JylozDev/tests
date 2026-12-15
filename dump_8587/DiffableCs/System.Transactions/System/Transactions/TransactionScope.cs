namespace System.Transactions;

public sealed class TransactionScope
{
	private static TransactionOptions defaultOptions; //Field offset: 0x0
	private bool completed; //Field offset: 0x10

	internal bool IsComplete
	{
		internal get { } //Length: 5
	}

	private static TransactionScope() { }

	internal bool get_IsComplete() { }

}

