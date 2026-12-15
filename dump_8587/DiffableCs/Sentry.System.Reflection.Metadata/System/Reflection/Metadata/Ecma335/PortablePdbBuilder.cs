namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PortablePdbBuilder
{
	private Blob _pdbIdBlob; //Field offset: 0x10
	private readonly MethodDefinitionHandle _entryPoint; //Field offset: 0x20
	private readonly MetadataBuilder _builder; //Field offset: 0x28
	private readonly SerializedMetadata _serializedMetadata; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<IEnumerable`1<Blob>, BlobContentId> <IdProvider>k__BackingField; //Field offset: 0x38

	public ushort FormatVersion
	{
		 get { } //Length: 6
	}

	public Func<IEnumerable`1<Blob>, BlobContentId> IdProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string MetadataVersion
	{
		 get { } //Length: 44
	}

	[NullableContext(0)]
	public PortablePdbBuilder(MetadataBuilder tablesAndHeaps, ImmutableArray<Int32> typeSystemRowCounts, MethodDefinitionHandle entryPoint, Func<IEnumerable`1<Blob>, BlobContentId> idProvider = null) { }

	public ushort get_FormatVersion() { }

	[CompilerGenerated]
	public Func<IEnumerable`1<Blob>, BlobContentId> get_IdProvider() { }

	public string get_MetadataVersion() { }

	public BlobContentId Serialize(BlobBuilder builder) { }

	private void SerializeStandalonePdbStream(BlobBuilder builder) { }

	private static void ValidateTypeSystemRowCounts(ImmutableArray<Int32> typeSystemRowCounts) { }

}

