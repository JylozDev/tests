namespace Framework.Value.Format;

public interface IFormat
{

	public IValue Decode(ReadOnlySpan<Byte> data) { }

	[NullableContext(1)]
	public void Encode(IValue value, IBufferWriter<Byte> buffer) { }

	public bool TryDecode(ReadOnlySpan<Byte> data, out IValue value) { }

}

