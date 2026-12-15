namespace System.Text.Json.Serialization;

public enum JsonKnownReferenceHandler : int
{
	Unspecified = 0,
	Preserve = 1,
	IgnoreCycles = 2,
}

