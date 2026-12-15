namespace System.Reflection.PortableExecutable;

[IsReadOnly]
internal struct DebugDirectoryEntry
{
	internal const int Size = 28; //Field offset: 0x0
	[CompilerGenerated]
	private readonly uint <Stamp>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ushort <MajorVersion>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly ushort <MinorVersion>k__BackingField; //Field offset: 0x6
	[CompilerGenerated]
	private readonly DebugDirectoryEntryType <Type>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <DataSize>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly int <DataRelativeVirtualAddress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <DataPointer>k__BackingField; //Field offset: 0x14

	public int DataPointer
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int DataRelativeVirtualAddress
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int DataSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsPortableCodeView
	{
		 get { } //Length: 13
	}

	public ushort MajorVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ushort MinorVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public uint Stamp
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public DebugDirectoryEntryType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DebugDirectoryEntry(uint stamp, ushort majorVersion, ushort minorVersion, DebugDirectoryEntryType type, int dataSize, int dataRelativeVirtualAddress, int dataPointer) { }

	[CompilerGenerated]
	public int get_DataPointer() { }

	[CompilerGenerated]
	public int get_DataRelativeVirtualAddress() { }

	[CompilerGenerated]
	public int get_DataSize() { }

	public bool get_IsPortableCodeView() { }

	[CompilerGenerated]
	public ushort get_MajorVersion() { }

	[CompilerGenerated]
	public ushort get_MinorVersion() { }

	[CompilerGenerated]
	public uint get_Stamp() { }

	[CompilerGenerated]
	public DebugDirectoryEntryType get_Type() { }

}

