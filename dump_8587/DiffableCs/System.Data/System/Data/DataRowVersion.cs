namespace System.Data;

public enum DataRowVersion : int
{
	Original = 256,
	Current = 512,
	Proposed = 1024,
	Default = 1536,
}

