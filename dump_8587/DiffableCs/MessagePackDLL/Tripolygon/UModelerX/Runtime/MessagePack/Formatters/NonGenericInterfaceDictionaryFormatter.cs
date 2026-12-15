namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NonGenericInterfaceDictionaryFormatter : IMessagePackFormatter<IDictionary>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<IDictionary> Instance; //Field offset: 0x0

	private static NonGenericInterfaceDictionaryFormatter() { }

	private NonGenericInterfaceDictionaryFormatter() { }

	public override IDictionary Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, IDictionary value, IFormatterResolver formatterResolver) { }

}

