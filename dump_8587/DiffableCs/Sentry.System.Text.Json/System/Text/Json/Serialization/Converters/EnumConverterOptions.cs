namespace System.Text.Json.Serialization.Converters;

[Flags]
internal enum EnumConverterOptions : int
{
	AllowStrings = 1,
	AllowNumbers = 2,
}

