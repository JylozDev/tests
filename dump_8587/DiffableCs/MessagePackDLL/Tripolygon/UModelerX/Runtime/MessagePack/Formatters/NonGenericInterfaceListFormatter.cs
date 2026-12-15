namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NonGenericInterfaceListFormatter : IMessagePackFormatter<IList>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<IList> Instance; //Field offset: 0x0

	private static NonGenericInterfaceListFormatter() { }

	private NonGenericInterfaceListFormatter() { }

	public override IList Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, IList value, IFormatterResolver formatterResolver) { }

}

