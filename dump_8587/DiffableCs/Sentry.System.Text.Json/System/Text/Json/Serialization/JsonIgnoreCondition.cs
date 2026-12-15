namespace System.Text.Json.Serialization;

internal enum JsonIgnoreCondition : int
{
	Never = 0,
	Always = 1,
	WhenWritingDefault = 2,
	WhenWritingNull = 3,
}

