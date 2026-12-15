namespace System.Data.SqlTypes;

internal enum SqlBytesCharsState : int
{
	Null = 0,
	Buffer = 1,
	Stream = 3,
}

