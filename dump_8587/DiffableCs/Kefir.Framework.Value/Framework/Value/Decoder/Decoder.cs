namespace Framework.Value.Decoder;

public abstract class Decoder : IDecoder
{

	protected Decoder() { }

	public abstract IValue Decode(ReadOnlySpan<Byte> data) { }

	public override bool TryDecode(ReadOnlySpan<Byte> data, out IValue value) { }

}

