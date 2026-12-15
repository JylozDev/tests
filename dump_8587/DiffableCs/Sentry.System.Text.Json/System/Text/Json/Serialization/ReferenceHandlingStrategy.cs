namespace System.Text.Json.Serialization;

internal enum ReferenceHandlingStrategy : int
{
	None = 0,
	Preserve = 1,
	IgnoreCycles = 2,
}

