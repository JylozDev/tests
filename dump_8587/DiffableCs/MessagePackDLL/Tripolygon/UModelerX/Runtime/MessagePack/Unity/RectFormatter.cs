namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class RectFormatter : IMessagePackFormatter<Rect>, IMessagePackFormatter
{

	public RectFormatter() { }

	public override Rect Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Rect value, IFormatterResolver formatterResolver) { }

}

