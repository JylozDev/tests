namespace System.Text.Json.Serialization;

[Flags]
internal enum JsonNumberHandling : int
{
	Strict = 0,
	AllowReadingFromString = 1,
	WriteAsString = 2,
	AllowNamedFloatingPointLiterals = 4,
}

