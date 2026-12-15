namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public class UnityResolver : IFormatterResolver
{
	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	public static IFormatterResolver Instance; //Field offset: 0x0

	private static UnityResolver() { }

	private UnityResolver() { }

	public override IMessagePackFormatter<T> GetFormatter() { }

}

