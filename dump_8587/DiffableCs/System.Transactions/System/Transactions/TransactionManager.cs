namespace System.Transactions;

public static class TransactionManager
{
	private static TimeSpan defaultTimeout; //Field offset: 0x0
	private static TimeSpan maxTimeout; //Field offset: 0x8

	public static TimeSpan DefaultTimeout
	{
		 get { } //Length: 78
	}

	private static TransactionManager() { }

	public static TimeSpan get_DefaultTimeout() { }

}

