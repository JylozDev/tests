namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class DynamicContractlessObjectResolverAllowPrivate : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static readonly DynamicContractlessObjectResolverAllowPrivate Instance; //Field offset: 0x0

	private static DynamicContractlessObjectResolverAllowPrivate() { }

	public DynamicContractlessObjectResolverAllowPrivate() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

