namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class Vector2Formatter : IMessagePackFormatter<Vector2>, IMessagePackFormatter
{

	public Vector2Formatter() { }

	public override Vector2 Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Vector2 value, IFormatterResolver formatterResolver) { }

}

