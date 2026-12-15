namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class ColorFormatter : IMessagePackFormatter<Color>, IMessagePackFormatter
{

	public ColorFormatter() { }

	public override Color Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Color value, IFormatterResolver formatterResolver) { }

}

