namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class DynamicObjectResolverAllowPrivate : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static readonly DynamicObjectResolverAllowPrivate Instance; //Field offset: 0x0

	private static DynamicObjectResolverAllowPrivate() { }

	private DynamicObjectResolverAllowPrivate() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

