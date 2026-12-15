namespace System.Text.Json.Serialization;

[Flags]
internal enum JsonSourceGenerationMode : int
{
	Default = 0,
	Metadata = 1,
	Serialization = 2,
}

