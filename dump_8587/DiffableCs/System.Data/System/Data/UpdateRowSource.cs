namespace System.Data;

public enum UpdateRowSource : int
{
	None = 0,
	OutputParameters = 1,
	FirstReturnedRecord = 2,
	Both = 3,
}

