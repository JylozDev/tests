namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal class AnonymousSerializableFormatter : IMessagePackFormatter<T>, IMessagePackFormatter
{
	private readonly Byte[][] stringByteKeysField; //Field offset: 0x0
	private readonly Object[] serializeCustomFormatters; //Field offset: 0x0
	private readonly Object[] deserializeCustomFormatters; //Field offset: 0x0
	private readonly AnonymousSerializeFunc<T> serialize; //Field offset: 0x0
	private readonly AnonymousDeserializeFunc<T> deserialize; //Field offset: 0x0

	public AnonymousSerializableFormatter`1(Byte[][] stringByteKeysField, Object[] serializeCustomFormatters, Object[] deserializeCustomFormatters, AnonymousSerializeFunc<T> serialize, AnonymousDeserializeFunc<T> deserialize) { }

	public override T Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, T value, IFormatterResolver formatterResolver) { }

}

