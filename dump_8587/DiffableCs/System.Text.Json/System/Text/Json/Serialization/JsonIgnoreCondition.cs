namespace System.Text.Json.Serialization;

public enum JsonIgnoreCondition : int
{
	Never = 0,
	Always = 1,
	WhenWritingDefault = 2,
	WhenWritingNull = 3,
	WhenWriting = 4,
	WhenReading = 5,
}

