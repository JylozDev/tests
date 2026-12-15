namespace Framework.Value.Decoder;

public interface IDecoder
{

	public IValue Decode(ReadOnlySpan<Byte> data) { }

	public bool TryDecode(ReadOnlySpan<Byte> data, out IValue value) { }

}

