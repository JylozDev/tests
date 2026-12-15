namespace System.Reflection.PortableExecutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PEReader : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DebugDirectoryEntry, Boolean> <>9__38_0; //Field offset: 0x8
		public static Func<DebugDirectoryEntry, Boolean> <>9__38_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryOpenAssociatedPortablePdb>b__38_0(DebugDirectoryEntry e) { }

		internal bool <TryOpenAssociatedPortablePdb>b__38_1(DebugDirectoryEntry e) { }

	}

	[CompilerGenerated]
	private readonly bool <IsLoadedImage>k__BackingField; //Field offset: 0x10
	private MemoryBlockProvider _peImage; //Field offset: 0x18
	private PEHeaders _lazyPEHeaders; //Field offset: 0x20
	private AbstractMemoryBlock _lazyMetadataBlock; //Field offset: 0x28
	private AbstractMemoryBlock _lazyImageBlock; //Field offset: 0x30
	private AbstractMemoryBlock[] _lazyPESectionBlocks; //Field offset: 0x38

	public bool HasMetadata
	{
		 get { } //Length: 50
	}

	public bool IsEntireImageAvailable
	{
		 get { } //Length: 19
	}

	public bool IsLoadedImage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PEHeaders PEHeaders
	{
		 get { } //Length: 43
	}

	[NullableContext(0)]
	public PEReader(Byte* peImage, int size) { }

	[NullableContext(0)]
	public PEReader(Byte* peImage, int size, bool isLoadedImage) { }

	public PEReader(Stream peStream) { }

	public PEReader(Stream peStream, PEStreamOptions options) { }

	public PEReader(Stream peStream, PEStreamOptions options, int size) { }

	[NullableContext(0)]
	public PEReader(ImmutableArray<Byte> peImage) { }

	internal static CodeViewDebugDirectoryData DecodeCodeViewDebugDirectoryData(AbstractMemoryBlock block) { }

	[NullableContext(0)]
	internal static ImmutableArray<Byte> DecodeEmbeddedPortablePdbDebugDirectoryData(AbstractMemoryBlock block) { }

	internal static PdbChecksumDebugDirectoryData DecodePdbChecksumDebugDirectoryData(AbstractMemoryBlock block) { }

	public override void Dispose() { }

	public bool get_HasMetadata() { }

	public bool get_IsEntireImageAvailable() { }

	[CompilerGenerated]
	public bool get_IsLoadedImage() { }

	public PEHeaders get_PEHeaders() { }

	private AbstractMemoryBlock GetDebugDirectoryEntryDataBlock(DebugDirectoryEntry entry) { }

	public PEMemoryBlock GetEntireImage() { }

	private AbstractMemoryBlock GetEntireImageBlock() { }

	public PEMemoryBlock GetMetadata() { }

	private AbstractMemoryBlock GetMetadataBlock() { }

	private MemoryBlockProvider GetPEImage() { }

	private AbstractMemoryBlock GetPESectionBlock(int index) { }

	public PEMemoryBlock GetSectionData(int relativeVirtualAddress) { }

	public PEMemoryBlock GetSectionData(string sectionName) { }

	private void InitializePEHeaders() { }

	public CodeViewDebugDirectoryData ReadCodeViewDebugDirectoryData(DebugDirectoryEntry entry) { }

	[NullableContext(0)]
	public ImmutableArray<DebugDirectoryEntry> ReadDebugDirectory() { }

	[NullableContext(0)]
	internal static ImmutableArray<DebugDirectoryEntry> ReadDebugDirectoryEntries(BlobReader reader) { }

	public MetadataReaderProvider ReadEmbeddedPortablePdbDebugDirectoryData(DebugDirectoryEntry entry) { }

	public PdbChecksumDebugDirectoryData ReadPdbChecksumDebugDirectoryData(DebugDirectoryEntry entry) { }

	private static PEHeaders ReadPEHeadersNoLock(Stream stream, long imageStartPosition, int imageSize, bool isLoadedImage) { }

	[NullableContext(2)]
	public bool TryOpenAssociatedPortablePdb(string peImagePath, Func<String, Stream> pdbFileStreamProvider, out MetadataReaderProvider pdbReaderProvider, out string pdbPath) { }

	private bool TryOpenCodeViewPortablePdb(DebugDirectoryEntry codeViewEntry, string peImageDirectory, Func<String, Stream> pdbFileStreamProvider, out MetadataReaderProvider provider, out string pdbPath, ref Exception errorToReport) { }

	private void TryOpenEmbeddedPortablePdb(DebugDirectoryEntry embeddedPdbEntry, ref bool openedEmbeddedPdb, ref MetadataReaderProvider provider, ref Exception errorToReport) { }

	private bool TryOpenPortablePdbFile(string path, BlobContentId id, Func<String, Stream> pdbFileStreamProvider, out MetadataReaderProvider provider, ref Exception errorToReport) { }

	internal static void ValidateEmbeddedPortablePdbVersion(DebugDirectoryEntry entry) { }

}

