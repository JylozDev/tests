namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class GradientModeFormatter : IMessagePackFormatter<GradientMode>, IMessagePackFormatter
{

	public GradientModeFormatter() { }

	public override GradientMode Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, GradientMode value, IFormatterResolver formatterResolver) { }

}

