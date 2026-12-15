namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class GradientAlphaKeyFormatter : IMessagePackFormatter<GradientAlphaKey>, IMessagePackFormatter
{

	public GradientAlphaKeyFormatter() { }

	public override GradientAlphaKey Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, GradientAlphaKey value, IFormatterResolver formatterResolver) { }

}

