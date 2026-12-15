namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class Color32Formatter : IMessagePackFormatter<Color32>, IMessagePackFormatter
{

	public Color32Formatter() { }

	public override Color32 Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Color32 value, IFormatterResolver formatterResolver) { }

}

