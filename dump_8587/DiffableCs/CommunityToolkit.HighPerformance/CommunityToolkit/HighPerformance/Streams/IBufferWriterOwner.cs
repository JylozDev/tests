namespace CommunityToolkit.HighPerformance.Streams;

[IsReadOnly]
internal struct IBufferWriterOwner : IBufferWriter<Byte>
{
	[Nullable(1)]
	private readonly IBufferWriter<Byte> writer; //Field offset: 0x0

	[NullableContext(1)]
	public IBufferWriterOwner(IBufferWriter<Byte> writer) { }

	public override void Advance(int count) { }

	public override Memory<Byte> GetMemory(int sizeHint = 0) { }

	public override Span<Byte> GetSpan(int sizeHint = 0) { }

}

