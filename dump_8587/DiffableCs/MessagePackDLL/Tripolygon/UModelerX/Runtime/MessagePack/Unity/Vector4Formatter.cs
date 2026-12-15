namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class Vector4Formatter : IMessagePackFormatter<Vector4>, IMessagePackFormatter
{

	public Vector4Formatter() { }

	public override Vector4 Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Vector4 value, IFormatterResolver formatterResolver) { }

}

