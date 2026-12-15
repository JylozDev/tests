namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class CompositeResolver : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static readonly CompositeResolver Instance; //Field offset: 0x0
	private static bool isFreezed; //Field offset: 0x8
	private static IMessagePackFormatter[] formatters; //Field offset: 0x10
	private static IFormatterResolver[] resolvers; //Field offset: 0x18

	private static CompositeResolver() { }

	private CompositeResolver() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

	public static void Register(IFormatterResolver[] resolvers) { }

	public static void Register(IMessagePackFormatter[] formatters) { }

	public static void Register(IMessagePackFormatter[] formatters, IFormatterResolver[] resolvers) { }

	public static void RegisterAndSetAsDefault(IFormatterResolver[] resolvers) { }

	public static void RegisterAndSetAsDefault(IMessagePackFormatter[] formatters) { }

	public static void RegisterAndSetAsDefault(IMessagePackFormatter[] formatters, IFormatterResolver[] resolvers) { }

}

