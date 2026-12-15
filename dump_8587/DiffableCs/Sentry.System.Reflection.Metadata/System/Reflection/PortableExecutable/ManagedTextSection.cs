namespace System.Reflection.PortableExecutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ManagedTextSection
{
	public const int ManagedResourcesDataAlignment = 8; //Field offset: 0x0
	private const string CorEntryPointDll = "mscoree.dll"; //Field offset: 0x0
	public const int MappedFieldDataAlignment = 8; //Field offset: 0x0
	private const int CorHeaderSize = 72; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Characteristics <ImageCharacteristics>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Machine <Machine>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private readonly int <ILStreamSize>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <MetadataSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <ResourceDataSize>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <StrongNameSignatureSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <DebugDataSize>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <MappedFieldDataSize>k__BackingField; //Field offset: 0x28

	private string CorEntryPointName
	{
		private get { } //Length: 79
	}

	public int DebugDataSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ILStreamSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Characteristics ImageCharacteristics
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool Is32Bit
	{
		 get { } //Length: 38
	}

	public Machine Machine
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MappedFieldDataSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MetadataSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int OffsetToILStream
	{
		 get { } //Length: 47
	}

	internal bool Requires64bits
	{
		internal get { } //Length: 38
	}

	internal bool RequiresStartupStub
	{
		internal get { } //Length: 23
	}

	public int ResourceDataSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	private int SizeOfImportAddressTable
	{
		private get { } //Length: 52
	}

	private int SizeOfImportTable
	{
		private get { } //Length: 156
	}

	private static int SizeOfNameTable
	{
		private get { } //Length: 60
	}

	private int SizeOfRuntimeStartupStub
	{
		private get { } //Length: 53
	}

	public int StrongNameSignatureSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ManagedTextSection(Characteristics imageCharacteristics, Machine machine, int ilStreamSize, int metadataSize, int resourceDataSize, int strongNameSignatureSize, int debugDataSize, int mappedFieldDataSize) { }

	public int CalculateOffsetToMappedFieldDataStream() { }

	internal int ComputeOffsetToDebugDirectory() { }

	private int ComputeOffsetToImportTable() { }

	private int ComputeOffsetToMetadata() { }

	public int ComputeSizeOfTextSection() { }

	private string get_CorEntryPointName() { }

	[CompilerGenerated]
	public int get_DebugDataSize() { }

	[CompilerGenerated]
	public int get_ILStreamSize() { }

	[CompilerGenerated]
	public Characteristics get_ImageCharacteristics() { }

	public bool get_Is32Bit() { }

	[CompilerGenerated]
	public Machine get_Machine() { }

	[CompilerGenerated]
	public int get_MappedFieldDataSize() { }

	[CompilerGenerated]
	public int get_MetadataSize() { }

	public int get_OffsetToILStream() { }

	internal bool get_Requires64bits() { }

	internal bool get_RequiresStartupStub() { }

	[CompilerGenerated]
	public int get_ResourceDataSize() { }

	private int get_SizeOfImportAddressTable() { }

	private int get_SizeOfImportTable() { }

	private static int get_SizeOfNameTable() { }

	private int get_SizeOfRuntimeStartupStub() { }

	[CompilerGenerated]
	public int get_StrongNameSignatureSize() { }

	public DirectoryEntry GetCorHeaderDirectoryEntry(int rva) { }

	public int GetEntryPointAddress(int rva) { }

	public DirectoryEntry GetImportAddressTableDirectoryEntry(int rva) { }

	public DirectoryEntry GetImportTableDirectoryEntry(int rva) { }

	public void Serialize(BlobBuilder builder, int relativeVirtualAddess, int entryPointTokenOrRelativeVirtualAddress, CorFlags corFlags, ulong baseAddress, BlobBuilder metadataBuilder, BlobBuilder ilBuilder, BlobBuilder mappedFieldDataBuilderOpt, BlobBuilder resourceBuilderOpt, BlobBuilder debugDataBuilderOpt, out Blob strongNameSignature) { }

	private void WriteCorHeader(BlobBuilder builder, int textSectionRva, int entryPointTokenOrRva, CorFlags corFlags) { }

	private void WriteImportAddressTable(BlobBuilder builder, int importTableRva) { }

	private void WriteImportTable(BlobBuilder builder, int importTableRva, int importAddressTableRva) { }

	private static void WriteNameTable(BlobBuilder builder) { }

	private void WriteRuntimeStartupStub(BlobBuilder sectionBuilder, int importAddressTableRva, ulong baseAddress) { }

}

