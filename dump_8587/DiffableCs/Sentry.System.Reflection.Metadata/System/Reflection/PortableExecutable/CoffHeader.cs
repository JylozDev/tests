namespace System.Reflection.PortableExecutable;

internal sealed class CoffHeader
{
	internal const int Size = 20; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Machine <Machine>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly short <NumberOfSections>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private readonly int <TimeDateStamp>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <PointerToSymbolTable>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <NumberOfSymbols>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly short <SizeOfOptionalHeader>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Characteristics <Characteristics>k__BackingField; //Field offset: 0x22

	public Characteristics Characteristics
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Machine Machine
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public short NumberOfSections
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int NumberOfSymbols
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int PointerToSymbolTable
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public short SizeOfOptionalHeader
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int TimeDateStamp
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	internal CoffHeader(ref PEBinaryReader reader) { }

	[CompilerGenerated]
	public Characteristics get_Characteristics() { }

	[CompilerGenerated]
	public Machine get_Machine() { }

	[CompilerGenerated]
	public short get_NumberOfSections() { }

	[CompilerGenerated]
	public int get_NumberOfSymbols() { }

	[CompilerGenerated]
	public int get_PointerToSymbolTable() { }

	[CompilerGenerated]
	public short get_SizeOfOptionalHeader() { }

	[CompilerGenerated]
	public int get_TimeDateStamp() { }

}

