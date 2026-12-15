namespace System.Reflection.PortableExecutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PEHeaderBuilder
{
	[CompilerGenerated]
	private readonly Machine <Machine>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Characteristics <ImageCharacteristics>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private readonly byte <MajorLinkerVersion>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly byte <MinorLinkerVersion>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private readonly ulong <ImageBase>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <SectionAlignment>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <FileAlignment>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly ushort <MajorOperatingSystemVersion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ushort <MinorOperatingSystemVersion>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private readonly ushort <MajorImageVersion>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly ushort <MinorImageVersion>k__BackingField; //Field offset: 0x2E
	[CompilerGenerated]
	private readonly ushort <MajorSubsystemVersion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ushort <MinorSubsystemVersion>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	private readonly Subsystem <Subsystem>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly DllCharacteristics <DllCharacteristics>k__BackingField; //Field offset: 0x36
	[CompilerGenerated]
	private readonly ulong <SizeOfStackReserve>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ulong <SizeOfStackCommit>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ulong <SizeOfHeapReserve>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ulong <SizeOfHeapCommit>k__BackingField; //Field offset: 0x50

	public DllCharacteristics DllCharacteristics
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int FileAlignment
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ulong ImageBase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Characteristics ImageCharacteristics
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal bool Is32Bit
	{
		internal get { } //Length: 38
	}

	public Machine Machine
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

	public int SectionAlignment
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

	public Subsystem Subsystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PEHeaderBuilder(Machine machine = 0, int sectionAlignment = 8192, int fileAlignment = 512, ulong imageBase = 4194304, byte majorLinkerVersion = 48, byte minorLinkerVersion = 0, ushort majorOperatingSystemVersion = 4, ushort minorOperatingSystemVersion = 0, ushort majorImageVersion = 0, ushort minorImageVersion = 0, ushort majorSubsystemVersion = 4, ushort minorSubsystemVersion = 0, Subsystem subsystem = 3, DllCharacteristics dllCharacteristics = 34112, Characteristics imageCharacteristics = 8192, ulong sizeOfStackReserve = 1048576, ulong sizeOfStackCommit = 4096, ulong sizeOfHeapReserve = 1048576, ulong sizeOfHeapCommit = 4096) { }

	internal int ComputeSizeOfPEHeaders(int sectionCount) { }

	public static PEHeaderBuilder CreateExecutableHeader() { }

	public static PEHeaderBuilder CreateLibraryHeader() { }

	[CompilerGenerated]
	public DllCharacteristics get_DllCharacteristics() { }

	[CompilerGenerated]
	public int get_FileAlignment() { }

	[CompilerGenerated]
	public ulong get_ImageBase() { }

	[CompilerGenerated]
	public Characteristics get_ImageCharacteristics() { }

	internal bool get_Is32Bit() { }

	[CompilerGenerated]
	public Machine get_Machine() { }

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
	public int get_SectionAlignment() { }

	[CompilerGenerated]
	public ulong get_SizeOfHeapCommit() { }

	[CompilerGenerated]
	public ulong get_SizeOfHeapReserve() { }

	[CompilerGenerated]
	public ulong get_SizeOfStackCommit() { }

	[CompilerGenerated]
	public ulong get_SizeOfStackReserve() { }

	[CompilerGenerated]
	public Subsystem get_Subsystem() { }

}

