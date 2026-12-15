namespace System.Reflection.Metadata;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class PEReaderExtensions
{

	[Extension]
	public static MetadataReader GetMetadataReader(PEReader peReader) { }

	[Extension]
	public static MetadataReader GetMetadataReader(PEReader peReader, MetadataReaderOptions options) { }

	[Extension]
	public static MetadataReader GetMetadataReader(PEReader peReader, MetadataReaderOptions options, MetadataStringDecoder utf8Decoder) { }

	[Extension]
	public static MethodBodyBlock GetMethodBody(PEReader peReader, int relativeVirtualAddress) { }

}

