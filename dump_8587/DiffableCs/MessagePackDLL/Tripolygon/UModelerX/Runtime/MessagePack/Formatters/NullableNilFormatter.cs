namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public class NullableNilFormatter : IMessagePackFormatter<Nullable`1<Nil>>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<Nullable`1<Nil>> Instance; //Field offset: 0x0

	private static NullableNilFormatter() { }

	private NullableNilFormatter() { }

	public override Nullable<Nil> Deserialize(Byte[] bytes, int offset, IFormatterResolver typeResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Nil> value, IFormatterResolver typeResolver) { }

}

