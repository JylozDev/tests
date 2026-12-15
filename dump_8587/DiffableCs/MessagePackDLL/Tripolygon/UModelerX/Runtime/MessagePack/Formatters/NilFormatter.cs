namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public class NilFormatter : IMessagePackFormatter<Nil>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<Nil> Instance; //Field offset: 0x0

	private static NilFormatter() { }

	private NilFormatter() { }

	public override Nil Deserialize(Byte[] bytes, int offset, IFormatterResolver typeResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nil value, IFormatterResolver typeResolver) { }

}

