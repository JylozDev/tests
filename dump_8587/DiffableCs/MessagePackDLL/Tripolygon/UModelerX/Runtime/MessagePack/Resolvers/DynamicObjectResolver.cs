namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class DynamicObjectResolver : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static readonly DynamicObjectResolver Instance; //Field offset: 0x0
	private const string ModuleName = "MessagePack.Resolvers.DynamicObjectResolver"; //Field offset: 0x0
	internal static readonly DynamicAssembly assembly; //Field offset: 0x8

	private static DynamicObjectResolver() { }

	private DynamicObjectResolver() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

