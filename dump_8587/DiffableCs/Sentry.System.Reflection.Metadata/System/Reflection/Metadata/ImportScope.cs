namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ImportScope
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private ImportScopeHandle Handle
	{
		private get { } //Length: 4
	}

	public BlobHandle ImportsBlob
	{
		 get { } //Length: 42
	}

	public ImportScopeHandle Parent
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal ImportScope(MetadataReader reader, ImportScopeHandle handle) { }

	private ImportScopeHandle get_Handle() { }

	public BlobHandle get_ImportsBlob() { }

	public ImportScopeHandle get_Parent() { }

	public ImportDefinitionCollection GetImports() { }

}

