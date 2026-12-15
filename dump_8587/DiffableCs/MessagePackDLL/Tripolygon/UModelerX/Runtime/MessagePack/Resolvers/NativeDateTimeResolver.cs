namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class NativeDateTimeResolver : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static readonly IFormatterResolver Instance; //Field offset: 0x0

	private static NativeDateTimeResolver() { }

	private NativeDateTimeResolver() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

