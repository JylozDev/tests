namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class AttributeFormatterResolver : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static IFormatterResolver Instance; //Field offset: 0x0

	private static AttributeFormatterResolver() { }

	private AttributeFormatterResolver() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

