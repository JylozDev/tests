namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class PrimitiveObjectFormatter : IMessagePackFormatter<Object>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<Object> Instance; //Field offset: 0x0
	private static readonly Dictionary<Type, Int32> typeToJumpCode; //Field offset: 0x8

	private static PrimitiveObjectFormatter() { }

	private PrimitiveObjectFormatter() { }

	public override object Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public static bool IsSupportedType(Type type, TypeInfo typeInfo, object value) { }

	public override int Serialize(ref Byte[] bytes, int offset, object value, IFormatterResolver formatterResolver) { }

}

