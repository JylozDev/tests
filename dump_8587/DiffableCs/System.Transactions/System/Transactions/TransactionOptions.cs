namespace System.Transactions;

public struct TransactionOptions
{
	private IsolationLevel level; //Field offset: 0x0
	private TimeSpan timeout; //Field offset: 0x8

	internal TransactionOptions(IsolationLevel level, TimeSpan timeout) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(TransactionOptions x, TransactionOptions y) { }

}

