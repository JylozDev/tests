namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class WrapModeFormatter : IMessagePackFormatter<WrapMode>, IMessagePackFormatter
{

	public WrapModeFormatter() { }

	public override WrapMode Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, WrapMode value, IFormatterResolver formatterResolver) { }

}

