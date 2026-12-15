namespace System.Reflection.PortableExecutable;

internal sealed class CorHeader
{
	[CompilerGenerated]
	private readonly ushort <MajorRuntimeVersion>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ushort <MinorRuntimeVersion>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private readonly DirectoryEntry <MetadataDirectory>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly CorFlags <Flags>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <EntryPointTokenOrRelativeVirtualAddress>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DirectoryEntry <ResourcesDirectory>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly DirectoryEntry <StrongNameSignatureDirectory>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly DirectoryEntry <CodeManagerTableDirectory>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly DirectoryEntry <VtableFixupsDirectory>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly DirectoryEntry <ExportAddressTableJumpsDirectory>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly DirectoryEntry <ManagedNativeHeaderDirectory>k__BackingField; //Field offset: 0x4C

	public DirectoryEntry CodeManagerTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntryPointTokenOrRelativeVirtualAddress
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DirectoryEntry ExportAddressTableJumpsDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CorFlags Flags
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ushort MajorRuntimeVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirectoryEntry ManagedNativeHeaderDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirectoryEntry MetadataDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ushort MinorRuntimeVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirectoryEntry ResourcesDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirectoryEntry StrongNameSignatureDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirectoryEntry VtableFixupsDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal CorHeader(ref PEBinaryReader reader) { }

	[CompilerGenerated]
	public DirectoryEntry get_CodeManagerTableDirectory() { }

	[CompilerGenerated]
	public int get_EntryPointTokenOrRelativeVirtualAddress() { }

	[CompilerGenerated]
	public DirectoryEntry get_ExportAddressTableJumpsDirectory() { }

	[CompilerGenerated]
	public CorFlags get_Flags() { }

	[CompilerGenerated]
	public ushort get_MajorRuntimeVersion() { }

	[CompilerGenerated]
	public DirectoryEntry get_ManagedNativeHeaderDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_MetadataDirectory() { }

	[CompilerGenerated]
	public ushort get_MinorRuntimeVersion() { }

	[CompilerGenerated]
	public DirectoryEntry get_ResourcesDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_StrongNameSignatureDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_VtableFixupsDirectory() { }

}

