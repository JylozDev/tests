namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal sealed class ContractlessStandardResolverAllowPrivateCore : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static readonly IFormatterResolver Instance; //Field offset: 0x0
	private static readonly IFormatterResolver[] resolvers; //Field offset: 0x8

	private static ContractlessStandardResolverAllowPrivateCore() { }

	private ContractlessStandardResolverAllowPrivateCore() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

