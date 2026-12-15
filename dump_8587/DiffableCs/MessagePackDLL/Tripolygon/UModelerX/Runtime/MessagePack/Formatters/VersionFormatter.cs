namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class VersionFormatter : IMessagePackFormatter<Version>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<Version> Instance; //Field offset: 0x0

	private static VersionFormatter() { }

	private VersionFormatter() { }

	public override Version Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Version value, IFormatterResolver formatterResolver) { }

}

