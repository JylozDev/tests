namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct MetadataStringComparer
{
	private readonly MetadataReader _reader; //Field offset: 0x0

	internal MetadataStringComparer(MetadataReader reader) { }

	public bool Equals(StringHandle handle, string value) { }

	public bool Equals(StringHandle handle, string value, bool ignoreCase) { }

	public bool Equals(NamespaceDefinitionHandle handle, string value) { }

	public bool Equals(NamespaceDefinitionHandle handle, string value, bool ignoreCase) { }

	public bool Equals(DocumentNameBlobHandle handle, string value) { }

	public bool Equals(DocumentNameBlobHandle handle, string value, bool ignoreCase) { }

	public bool StartsWith(StringHandle handle, string value) { }

	public bool StartsWith(StringHandle handle, string value, bool ignoreCase) { }

}

