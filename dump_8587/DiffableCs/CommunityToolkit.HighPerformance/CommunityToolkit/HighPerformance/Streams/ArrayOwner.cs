namespace CommunityToolkit.HighPerformance.Streams;

[IsReadOnly]
internal struct ArrayOwner : ISpanOwner
{
	[Nullable(1)]
	private readonly Byte[] array; //Field offset: 0x0
	private readonly int offset; //Field offset: 0x8
	private readonly int length; //Field offset: 0xC

	public static ArrayOwner Empty
	{
		 get { } //Length: 88
	}

	public override int Length
	{
		 get { } //Length: 4
	}

	public override Memory<Byte> Memory
	{
		 get { } //Length: 99
	}

	public override Span<Byte> Span
	{
		 get { } //Length: 148
	}

	[NullableContext(1)]
	public ArrayOwner(Byte[] array, int offset, int length) { }

	public static ArrayOwner get_Empty() { }

	public override int get_Length() { }

	public override Memory<Byte> get_Memory() { }

	public override Span<Byte> get_Span() { }

}

