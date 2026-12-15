namespace System.Reflection.PortableExecutable;

internal sealed class PEHeader
{
	internal const int OffsetOfChecksum = 64; //Field offset: 0x0
	[CompilerGenerated]
	private readonly PEMagic <Magic>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly byte <MajorLinkerVersion>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private readonly byte <MinorLinkerVersion>k__BackingField; //Field offset: 0x13
	[CompilerGenerated]
	private readonly int <SizeOfCode>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <SizeOfInitializedData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <SizeOfUninitializedData>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <AddressOfEntryPoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <BaseOfCode>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <BaseOfData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ulong <ImageBase>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <SectionAlignment>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <FileAlignment>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly ushort <MajorOperatingSystemVersion>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ushort <MinorOperatingSystemVersion>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private readonly ushort <MajorImageVersion>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly ushort <MinorImageVersion>k__BackingField; //Field offset: 0x46
	[CompilerGenerated]
	private readonly ushort <MajorSubsystemVersion>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ushort <MinorSubsystemVersion>k__BackingField; //Field offset: 0x4A
	[CompilerGenerated]
	private readonly int <SizeOfImage>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly int <SizeOfHeaders>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly uint <CheckSum>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly Subsystem <Subsystem>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly DllCharacteristics <DllCharacteristics>k__BackingField; //Field offset: 0x5A
	[CompilerGenerated]
	private readonly ulong <SizeOfStackReserve>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ulong <SizeOfStackCommit>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ulong <SizeOfHeapReserve>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ulong <SizeOfHeapCommit>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly int <NumberOfRvaAndSizes>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly DirectoryEntry <ExportTableDirectory>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private readonly DirectoryEntry <ImportTableDirectory>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private readonly DirectoryEntry <ResourceTableDirectory>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly DirectoryEntry <ExceptionTableDirectory>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	private readonly DirectoryEntry <CertificateTableDirectory>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private readonly DirectoryEntry <BaseRelocationTableDirectory>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	private readonly DirectoryEntry <DebugTableDirectory>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private readonly DirectoryEntry <CopyrightTableDirectory>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private readonly DirectoryEntry <GlobalPointerTableDirectory>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	private readonly DirectoryEntry <ThreadLocalStorageTableDirectory>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private readonly DirectoryEntry <LoadConfigTableDirectory>k__BackingField; //Field offset: 0xD4
	[CompilerGenerated]
	private readonly DirectoryEntry <BoundImportTableDirectory>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private readonly DirectoryEntry <ImportAddressTableDirectory>k__BackingField; //Field offset: 0xE4
	[CompilerGenerated]
	private readonly DirectoryEntry <DelayImportTableDirectory>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	private readonly DirectoryEntry <CorHeaderTableDirectory>k__BackingField; //Field offset: 0xF4

	public int AddressOfEntryPoint
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BaseOfCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BaseOfData
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DirectoryEntry BaseRelocationTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry BoundImportTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry CertificateTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint CheckSum
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DirectoryEntry CopyrightTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry CorHeaderTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry DebugTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry DelayImportTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DllCharacteristics DllCharacteristics
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirectoryEntry ExceptionTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry ExportTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int FileAlignment
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DirectoryEntry GlobalPointerTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ulong ImageBase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirectoryEntry ImportAddressTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry ImportTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry LoadConfigTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PEMagic Magic
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ushort MajorImageVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public byte MajorLinkerVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ushort MajorOperatingSystemVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ushort MajorSubsystemVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ushort MinorImageVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public byte MinorLinkerVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ushort MinorOperatingSystemVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ushort MinorSubsystemVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int NumberOfRvaAndSizes
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public DirectoryEntry ResourceTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int SectionAlignment
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SizeOfCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SizeOfHeaders
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ulong SizeOfHeapCommit
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ulong SizeOfHeapReserve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SizeOfImage
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SizeOfInitializedData
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ulong SizeOfStackCommit
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ulong SizeOfStackReserve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SizeOfUninitializedData
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Subsystem Subsystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirectoryEntry ThreadLocalStorageTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal PEHeader(ref PEBinaryReader reader) { }

	[CompilerGenerated]
	public int get_AddressOfEntryPoint() { }

	[CompilerGenerated]
	public int get_BaseOfCode() { }

	[CompilerGenerated]
	public int get_BaseOfData() { }

	[CompilerGenerated]
	public DirectoryEntry get_BaseRelocationTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_BoundImportTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_CertificateTableDirectory() { }

	[CompilerGenerated]
	public uint get_CheckSum() { }

	[CompilerGenerated]
	public DirectoryEntry get_CopyrightTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_CorHeaderTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_DebugTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_DelayImportTableDirectory() { }

	[CompilerGenerated]
	public DllCharacteristics get_DllCharacteristics() { }

	[CompilerGenerated]
	public DirectoryEntry get_ExceptionTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_ExportTableDirectory() { }

	[CompilerGenerated]
	public int get_FileAlignment() { }

	[CompilerGenerated]
	public DirectoryEntry get_GlobalPointerTableDirectory() { }

	[CompilerGenerated]
	public ulong get_ImageBase() { }

	[CompilerGenerated]
	public DirectoryEntry get_ImportAddressTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_ImportTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_LoadConfigTableDirectory() { }

	[CompilerGenerated]
	public PEMagic get_Magic() { }

	[CompilerGenerated]
	public ushort get_MajorImageVersion() { }

	[CompilerGenerated]
	public byte get_MajorLinkerVersion() { }

	[CompilerGenerated]
	public ushort get_MajorOperatingSystemVersion() { }

	[CompilerGenerated]
	public ushort get_MajorSubsystemVersion() { }

	[CompilerGenerated]
	public ushort get_MinorImageVersion() { }

	[CompilerGenerated]
	public byte get_MinorLinkerVersion() { }

	[CompilerGenerated]
	public ushort get_MinorOperatingSystemVersion() { }

	[CompilerGenerated]
	public ushort get_MinorSubsystemVersion() { }

	[CompilerGenerated]
	public int get_NumberOfRvaAndSizes() { }

	[CompilerGenerated]
	public DirectoryEntry get_ResourceTableDirectory() { }

	[CompilerGenerated]
	public int get_SectionAlignment() { }

	[CompilerGenerated]
	public int get_SizeOfCode() { }

	[CompilerGenerated]
	public int get_SizeOfHeaders() { }

	[CompilerGenerated]
	public ulong get_SizeOfHeapCommit() { }

	[CompilerGenerated]
	public ulong get_SizeOfHeapReserve() { }

	[CompilerGenerated]
	public int get_SizeOfImage() { }

	[CompilerGenerated]
	public int get_SizeOfInitializedData() { }

	[CompilerGenerated]
	public ulong get_SizeOfStackCommit() { }

	[CompilerGenerated]
	public ulong get_SizeOfStackReserve() { }

	[CompilerGenerated]
	public int get_SizeOfUninitializedData() { }

	[CompilerGenerated]
	public Subsystem get_Subsystem() { }

	[CompilerGenerated]
	public DirectoryEntry get_ThreadLocalStorageTableDirectory() { }

	internal static int Size(bool is32Bit) { }

}

