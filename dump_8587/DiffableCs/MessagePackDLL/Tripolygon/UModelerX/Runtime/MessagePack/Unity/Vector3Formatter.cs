namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class Vector3Formatter : IMessagePackFormatter<Vector3>, IMessagePackFormatter
{

	public Vector3Formatter() { }

	public override Vector3 Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Vector3 value, IFormatterResolver formatterResolver) { }

}

