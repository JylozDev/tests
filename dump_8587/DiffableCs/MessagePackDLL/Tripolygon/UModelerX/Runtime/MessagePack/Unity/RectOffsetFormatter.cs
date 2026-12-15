namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class RectOffsetFormatter : IMessagePackFormatter<RectOffset>, IMessagePackFormatter
{

	public RectOffsetFormatter() { }

	public override RectOffset Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, RectOffset value, IFormatterResolver formatterResolver) { }

}

