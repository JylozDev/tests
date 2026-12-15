namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class DynamicEnumResolver : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static readonly DynamicEnumResolver Instance; //Field offset: 0x0
	private const string ModuleName = "MessagePack.Resolvers.DynamicEnumResolver"; //Field offset: 0x0
	private static readonly DynamicAssembly assembly; //Field offset: 0x8
	private static int nameSequence; //Field offset: 0x10

	private static DynamicEnumResolver() { }

	private DynamicEnumResolver() { }

	private static TypeInfo BuildType(Type enumType) { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

