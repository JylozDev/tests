namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class QuaternionFormatter : IMessagePackFormatter<Quaternion>, IMessagePackFormatter
{

	public QuaternionFormatter() { }

	public override Quaternion Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Quaternion value, IFormatterResolver formatterResolver) { }

}

