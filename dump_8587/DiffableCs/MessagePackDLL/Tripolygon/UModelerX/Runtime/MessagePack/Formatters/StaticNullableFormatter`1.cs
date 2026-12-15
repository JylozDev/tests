namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class StaticNullableFormatter : IMessagePackFormatter<Nullable`1<T>>, IMessagePackFormatter
{
	private readonly IMessagePackFormatter<T> underlyingFormatter; //Field offset: 0x0

	public StaticNullableFormatter`1(IMessagePackFormatter<T> underlyingFormatter) { }

	public override Nullable<T> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<T> value, IFormatterResolver formatterResolver) { }

}

