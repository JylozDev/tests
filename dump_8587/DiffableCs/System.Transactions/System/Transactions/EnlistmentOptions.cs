namespace System.Transactions;

[Flags]
public enum EnlistmentOptions : int
{
	None = 0,
	EnlistDuringPrepareRequired = 1,
}

