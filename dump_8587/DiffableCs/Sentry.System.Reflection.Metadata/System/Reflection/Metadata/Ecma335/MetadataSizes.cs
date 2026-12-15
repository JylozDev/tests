namespace System.Reflection.Metadata.Ecma335;

internal sealed class MetadataSizes
{
	private const int StreamAlignment = 4; //Field offset: 0x0
	internal const ulong SortedDebugTables = 55169095435288576; //Field offset: 0x0
	internal const int PdbIdSize = 20; //Field offset: 0x0
	internal const int MaxMetadataVersionByteCount = 254; //Field offset: 0x0
	internal readonly int MetadataVersionPaddedLength; //Field offset: 0x10
	internal readonly bool IsEncDelta; //Field offset: 0x14
	internal readonly bool IsCompressed; //Field offset: 0x15
	internal readonly bool BlobReferenceIsSmall; //Field offset: 0x16
	internal readonly bool StringReferenceIsSmall; //Field offset: 0x17
	internal readonly bool GuidReferenceIsSmall; //Field offset: 0x18
	internal readonly bool CustomAttributeTypeCodedIndexIsSmall; //Field offset: 0x19
	internal readonly bool DeclSecurityCodedIndexIsSmall; //Field offset: 0x1A
	internal readonly bool EventDefReferenceIsSmall; //Field offset: 0x1B
	internal readonly bool FieldDefReferenceIsSmall; //Field offset: 0x1C
	internal readonly bool GenericParamReferenceIsSmall; //Field offset: 0x1D
	internal readonly bool HasConstantCodedIndexIsSmall; //Field offset: 0x1E
	internal readonly bool HasCustomAttributeCodedIndexIsSmall; //Field offset: 0x1F
	internal readonly bool HasFieldMarshalCodedIndexIsSmall; //Field offset: 0x20
	internal readonly bool HasSemanticsCodedIndexIsSmall; //Field offset: 0x21
	internal readonly bool ImplementationCodedIndexIsSmall; //Field offset: 0x22
	internal readonly bool MemberForwardedCodedIndexIsSmall; //Field offset: 0x23
	internal readonly bool MemberRefParentCodedIndexIsSmall; //Field offset: 0x24
	internal readonly bool MethodDefReferenceIsSmall; //Field offset: 0x25
	internal readonly bool MethodDefOrRefCodedIndexIsSmall; //Field offset: 0x26
	internal readonly bool ModuleRefReferenceIsSmall; //Field offset: 0x27
	internal readonly bool ParameterReferenceIsSmall; //Field offset: 0x28
	internal readonly bool PropertyDefReferenceIsSmall; //Field offset: 0x29
	internal readonly bool ResolutionScopeCodedIndexIsSmall; //Field offset: 0x2A
	internal readonly bool TypeDefReferenceIsSmall; //Field offset: 0x2B
	internal readonly bool TypeDefOrRefCodedIndexIsSmall; //Field offset: 0x2C
	internal readonly bool TypeOrMethodDefCodedIndexIsSmall; //Field offset: 0x2D
	internal readonly bool DocumentReferenceIsSmall; //Field offset: 0x2E
	internal readonly bool LocalVariableReferenceIsSmall; //Field offset: 0x2F
	internal readonly bool LocalConstantReferenceIsSmall; //Field offset: 0x30
	internal readonly bool ImportScopeReferenceIsSmall; //Field offset: 0x31
	internal readonly bool HasCustomDebugInformationCodedIndexIsSmall; //Field offset: 0x32
	[CompilerGenerated]
	private readonly ImmutableArray<Int32> <HeapSizes>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ImmutableArray<Int32> <RowCounts>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ImmutableArray<Int32> <ExternalRowCounts>k__BackingField; //Field offset: 0x48
	internal readonly ulong PresentTablesMask; //Field offset: 0x50
	internal readonly ulong ExternalTablesMask; //Field offset: 0x58
	internal readonly int MetadataStreamStorageSize; //Field offset: 0x60
	internal readonly int MetadataTableStreamSize; //Field offset: 0x64
	internal readonly int StandalonePdbStreamSize; //Field offset: 0x68

	public ImmutableArray<Int32> ExternalRowCounts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ImmutableArray<Int32> HeapSizes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal bool IsStandaloneDebugMetadata
	{
		internal get { } //Length: 8
	}

	internal int MetadataHeaderSize
	{
		internal get { } //Length: 41
	}

	internal int MetadataSize
	{
		internal get { } //Length: 54
	}

	public ImmutableArray<Int32> RowCounts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal MetadataSizes(ImmutableArray<Int32> rowCounts, ImmutableArray<Int32> externalRowCounts, ImmutableArray<Int32> heapSizes, int metadataVersionByteCount, bool isStandaloneDebugMetadata) { }

	internal int CalculateStandalonePdbStreamSize() { }

	internal int CalculateTableStreamHeaderSize() { }

	private static ulong ComputeNonEmptyTableMask(ImmutableArray<Int32> rowCounts) { }

	[CompilerGenerated]
	public ImmutableArray<Int32> get_ExternalRowCounts() { }

	[CompilerGenerated]
	public ImmutableArray<Int32> get_HeapSizes() { }

	internal bool get_IsStandaloneDebugMetadata() { }

	internal int get_MetadataHeaderSize() { }

	internal int get_MetadataSize() { }

	[CompilerGenerated]
	public ImmutableArray<Int32> get_RowCounts() { }

	public int GetAlignedHeapSize(HeapIndex index) { }

	[NullableContext(1)]
	internal static int GetMetadataStreamHeaderSize(string streamName) { }

	private int GetTableSize(TableIndex index, int rowSize) { }

	internal bool IsPresent(TableIndex table) { }

	private bool IsReferenceSmall(int tagBitSize, TableIndex[] tables) { }

	private bool ReferenceFits(int bitCount, TableIndex[] tables) { }

}

