namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableFormatter : IMessagePackFormatter<Nullable`1<T>>, IMessagePackFormatter
{

	public NullableFormatter`1() { }

	public override Nullable<T> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<T> value, IFormatterResolver formatterResolver) { }

}

