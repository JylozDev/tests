namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class GradientFormatter : IMessagePackFormatter<Gradient>, IMessagePackFormatter
{

	public GradientFormatter() { }

	public override Gradient Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Gradient value, IFormatterResolver formatterResolver) { }

}

