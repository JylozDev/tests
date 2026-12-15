namespace System.Reflection.PortableExecutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PEHeaders
{
	internal const ushort DosSignature = 23117; //Field offset: 0x0
	internal const int PESignatureOffsetLocation = 60; //Field offset: 0x0
	internal const uint PESignature = 17744; //Field offset: 0x0
	internal const int PESignatureSize = 4; //Field offset: 0x0
	private readonly CoffHeader _coffHeader; //Field offset: 0x10
	private readonly PEHeader _peHeader; //Field offset: 0x18
	private readonly ImmutableArray<SectionHeader> _sectionHeaders; //Field offset: 0x20
	private readonly CorHeader _corHeader; //Field offset: 0x28
	private readonly bool _isLoadedImage; //Field offset: 0x30
	private readonly int _metadataStartOffset; //Field offset: 0x34
	private readonly int _metadataSize; //Field offset: 0x38
	private readonly int _coffHeaderStartOffset; //Field offset: 0x3C
	private readonly int _corHeaderStartOffset; //Field offset: 0x40
	private readonly int _peHeaderStartOffset; //Field offset: 0x44

	public CoffHeader CoffHeader
	{
		 get { } //Length: 5
	}

	public int CoffHeaderStartOffset
	{
		 get { } //Length: 4
	}

	[Nullable(2)]
	public CorHeader CorHeader
	{
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public int CorHeaderStartOffset
	{
		 get { } //Length: 4
	}

	public bool IsCoffOnly
	{
		 get { } //Length: 9
	}

	public bool IsConsoleApplication
	{
		 get { } //Length: 23
	}

	public bool IsDll
	{
		 get { } //Length: 35
	}

	public bool IsExe
	{
		 get { } //Length: 35
	}

	public int MetadataSize
	{
		 get { } //Length: 4
	}

	public int MetadataStartOffset
	{
		 get { } //Length: 4
	}

	[Nullable(2)]
	public PEHeader PEHeader
	{
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public int PEHeaderStartOffset
	{
		 get { } //Length: 4
	}

	[Nullable(0)]
	public ImmutableArray<SectionHeader> SectionHeaders
	{
		[NullableContext(0)]
		 get { } //Length: 5
	}

	public PEHeaders(Stream peStream) { }

	public PEHeaders(Stream peStream, int size) { }

	public PEHeaders(Stream peStream, int size, bool isLoadedImage) { }

	private void CalculateMetadataLocation(long peImageSize, out int start, out int size) { }

	public CoffHeader get_CoffHeader() { }

	public int get_CoffHeaderStartOffset() { }

	[NullableContext(2)]
	public CorHeader get_CorHeader() { }

	public int get_CorHeaderStartOffset() { }

	public bool get_IsCoffOnly() { }

	public bool get_IsConsoleApplication() { }

	public bool get_IsDll() { }

	public bool get_IsExe() { }

	public int get_MetadataSize() { }

	public int get_MetadataStartOffset() { }

	[NullableContext(2)]
	public PEHeader get_PEHeader() { }

	public int get_PEHeaderStartOffset() { }

	[NullableContext(0)]
	public ImmutableArray<SectionHeader> get_SectionHeaders() { }

	public int GetContainingSectionIndex(int relativeVirtualAddress) { }

	internal int IndexOfSection(string name) { }

	private ImmutableArray<SectionHeader> ReadSectionHeaders(ref PEBinaryReader reader) { }

	private void SkipDosHeader(ref PEBinaryReader reader, out bool isCOFFOnly) { }

	private bool TryCalculateCorHeaderOffset(long peStreamSize, out int startOffset) { }

	public bool TryGetDirectoryOffset(DirectoryEntry directory, out int offset) { }

	internal bool TryGetDirectoryOffset(DirectoryEntry directory, out int offset, bool canCrossSectionBoundary) { }

}

