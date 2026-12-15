namespace CommunityToolkit.HighPerformance.Streams;

[IsReadOnly]
internal struct MemoryManagerOwner : ISpanOwner
{
	[Nullable(1)]
	private readonly MemoryManager<Byte> memoryManager; //Field offset: 0x0
	private readonly int offset; //Field offset: 0x8
	private readonly int length; //Field offset: 0xC

	public override int Length
	{
		 get { } //Length: 4
	}

	public override Memory<Byte> Memory
	{
		 get { } //Length: 267
	}

	public override Span<Byte> Span
	{
		 get { } //Length: 228
	}

	[NullableContext(1)]
	public MemoryManagerOwner(MemoryManager<Byte> memoryManager, int offset, int length) { }

	public override int get_Length() { }

	public override Memory<Byte> get_Memory() { }

	public override Span<Byte> get_Span() { }

}

