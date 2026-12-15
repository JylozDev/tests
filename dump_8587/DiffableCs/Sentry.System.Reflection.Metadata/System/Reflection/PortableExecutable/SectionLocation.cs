namespace System.Reflection.PortableExecutable;

[IsReadOnly]
internal struct SectionLocation
{
	[CompilerGenerated]
	private readonly int <RelativeVirtualAddress>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <PointerToRawData>k__BackingField; //Field offset: 0x4

	public int PointerToRawData
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RelativeVirtualAddress
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public SectionLocation(int relativeVirtualAddress, int pointerToRawData) { }

	[CompilerGenerated]
	public int get_PointerToRawData() { }

	[CompilerGenerated]
	public int get_RelativeVirtualAddress() { }

}

