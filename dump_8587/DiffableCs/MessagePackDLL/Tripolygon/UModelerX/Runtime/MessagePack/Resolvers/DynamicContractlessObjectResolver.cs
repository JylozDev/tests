namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class DynamicContractlessObjectResolver : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static readonly DynamicContractlessObjectResolver Instance; //Field offset: 0x0
	private const string ModuleName = "MessagePack.Resolvers.DynamicContractlessObjectResolver"; //Field offset: 0x0
	private static readonly DynamicAssembly assembly; //Field offset: 0x8

	private static DynamicContractlessObjectResolver() { }

	private DynamicContractlessObjectResolver() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

