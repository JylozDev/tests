namespace CommunityToolkit.HighPerformance.Streams;

[IsReadOnly]
internal struct ArrayBufferWriterOwner : IBufferWriter<Byte>
{
	[Nullable(1)]
	private readonly ArrayPoolBufferWriter<Byte> writer; //Field offset: 0x0

	[NullableContext(1)]
	public ArrayBufferWriterOwner(ArrayPoolBufferWriter<Byte> writer) { }

	public override void Advance(int count) { }

	public override Memory<Byte> GetMemory(int sizeHint = 0) { }

	public override Span<Byte> GetSpan(int sizeHint = 0) { }

}

