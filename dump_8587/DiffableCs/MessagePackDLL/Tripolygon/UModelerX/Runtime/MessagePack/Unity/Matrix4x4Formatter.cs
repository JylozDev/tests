namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class Matrix4x4Formatter : IMessagePackFormatter<Matrix4x4>, IMessagePackFormatter
{

	public Matrix4x4Formatter() { }

	public override Matrix4x4 Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Matrix4x4 value, IFormatterResolver formatterResolver) { }

}

