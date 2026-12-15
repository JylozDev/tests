namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public interface IMessagePackFormatter : IMessagePackFormatter
{

	public T Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public int Serialize(ref Byte[] bytes, int offset, T value, IFormatterResolver formatterResolver) { }

}

