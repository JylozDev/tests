namespace Framework.Value.Format;

public class Format : IFormat
{
	[Nullable(1)]
	private readonly IDecoder _decoder; //Field offset: 0x10
	[Nullable(1)]
	private readonly Func<IBufferWriter`1<Byte>, IStream> _streamFactory; //Field offset: 0x18

	[NullableContext(1)]
	public Format(IDecoder decoder, Func<IBufferWriter`1<Byte>, IStream> streamFactory) { }

	public override IValue Decode(ReadOnlySpan<Byte> data) { }

	[NullableContext(1)]
	public override void Encode(IValue value, IBufferWriter<Byte> buffer) { }

	public override bool TryDecode(ReadOnlySpan<Byte> data, out IValue value) { }

}

