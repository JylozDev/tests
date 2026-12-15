namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class PrimitiveObjectResolver : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static IFormatterResolver Instance; //Field offset: 0x0

	private static PrimitiveObjectResolver() { }

	private PrimitiveObjectResolver() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

