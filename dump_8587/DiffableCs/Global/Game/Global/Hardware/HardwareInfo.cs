namespace Game.Global.Hardware;

public class HardwareInfo
{
	private const string _unknownValue = "unknown"; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <HasAvx2>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ProcessorVendor>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ProcessorName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <ProcessorIdentifier>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly uint <MicrocodeRevision>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <ProcessorCount>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly int <SystemMemoryMb>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <GraphicsVendorId>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly int <GraphicsMemoryMb>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly int <GraphicsShaderLevel>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly bool <SupportsComputeShaders>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <OperatingSystemMajorVersion>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly string <BiosVersion>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly string <BiosReleaseDate>k__BackingField; //Field offset: 0x58

	public string BiosReleaseDate
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string BiosVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int GraphicsMemoryMb
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int GraphicsShaderLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int GraphicsVendorId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool HasAvx2
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public uint MicrocodeRevision
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int OperatingSystemMajorVersion
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ProcessorCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string ProcessorIdentifier
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ProcessorName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ProcessorVendor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool SupportsComputeShaders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SystemMemoryMb
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public HardwareInfo(bool hasAvx2, string processorVendor, string processorName, string processorIdentifier, uint microcodeRevision, int processorCount, int systemMemoryMb, int graphicsVendorId, int graphicsMemoryMb, int graphicsShaderLevel, bool supportsComputeShaders, int operatingSystemMajorVersion, string biosVersion, string biosReleaseDate) { }

	[CompilerGenerated]
	public string get_BiosReleaseDate() { }

	[CompilerGenerated]
	public string get_BiosVersion() { }

	[CompilerGenerated]
	public int get_GraphicsMemoryMb() { }

	[CompilerGenerated]
	public int get_GraphicsShaderLevel() { }

	[CompilerGenerated]
	public int get_GraphicsVendorId() { }

	[CompilerGenerated]
	public bool get_HasAvx2() { }

	[CompilerGenerated]
	public uint get_MicrocodeRevision() { }

	[CompilerGenerated]
	public int get_OperatingSystemMajorVersion() { }

	[CompilerGenerated]
	public int get_ProcessorCount() { }

	[CompilerGenerated]
	public string get_ProcessorIdentifier() { }

	[CompilerGenerated]
	public string get_ProcessorName() { }

	[CompilerGenerated]
	public string get_ProcessorVendor() { }

	[CompilerGenerated]
	public bool get_SupportsComputeShaders() { }

	[CompilerGenerated]
	public int get_SystemMemoryMb() { }

}

