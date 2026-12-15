namespace Core;

public class JsonFormat : IFormat
{

	public JsonFormat() { }

	public override IValue Decode(ReadOnlySpan<Byte> data) { }

	public override void Encode(IValue value, IBufferWriter<Byte> buffer) { }

	private static IValue ReadValue(JsonElement element) { }

	public override bool TryDecode(ReadOnlySpan<Byte> data, out IValue value) { }

}

