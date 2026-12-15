namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal sealed class MetadataRootBuilder
{
	private const string DefaultMetadataVersionString = "v4.0.30319"; //Field offset: 0x0
	[Nullable(0)]
	internal static readonly ImmutableArray<Int32> EmptyRowCounts; //Field offset: 0x0
	private readonly MetadataBuilder _tablesAndHeaps; //Field offset: 0x10
	private readonly SerializedMetadata _serializedMetadata; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <MetadataVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <SuppressValidation>k__BackingField; //Field offset: 0x28

	public string MetadataVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MetadataSizes Sizes
	{
		 get { } //Length: 27
	}

	public bool SuppressValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static MetadataRootBuilder() { }

	public MetadataRootBuilder(MetadataBuilder tablesAndHeaps, string metadataVersion = null, bool suppressValidation = false) { }

	[CompilerGenerated]
	public string get_MetadataVersion() { }

	public MetadataSizes get_Sizes() { }

	[CompilerGenerated]
	public bool get_SuppressValidation() { }

	public void Serialize(BlobBuilder builder, int methodBodyStreamRva, int mappedFieldDataStreamRva) { }

}

