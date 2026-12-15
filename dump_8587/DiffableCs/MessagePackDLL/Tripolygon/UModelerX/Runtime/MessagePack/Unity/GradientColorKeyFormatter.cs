namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class GradientColorKeyFormatter : IMessagePackFormatter<GradientColorKey>, IMessagePackFormatter
{

	public GradientColorKeyFormatter() { }

	public override GradientColorKey Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, GradientColorKey value, IFormatterResolver formatterResolver) { }

}

