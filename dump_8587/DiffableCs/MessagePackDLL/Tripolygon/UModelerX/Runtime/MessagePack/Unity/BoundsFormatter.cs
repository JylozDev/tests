namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class BoundsFormatter : IMessagePackFormatter<Bounds>, IMessagePackFormatter
{

	public BoundsFormatter() { }

	public override Bounds Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Bounds value, IFormatterResolver formatterResolver) { }

}

