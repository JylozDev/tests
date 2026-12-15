namespace System.Reflection.Metadata;

[Flags]
internal enum MetadataReaderOptions : int
{
	None = 0,
	Default = 1,
	ApplyWindowsRuntimeProjections = 1,
}

