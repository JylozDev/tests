namespace System.Transactions;

public enum TransactionStatus : int
{
	Active = 0,
	Committed = 1,
	Aborted = 2,
	InDoubt = 3,
}

