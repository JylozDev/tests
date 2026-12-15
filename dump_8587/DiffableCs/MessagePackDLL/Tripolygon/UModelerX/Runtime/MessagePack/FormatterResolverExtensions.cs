namespace Tripolygon.UModelerX.Runtime.MessagePack;

[Extension]
public static class FormatterResolverExtensions
{

	[Extension]
	public static object GetFormatterDynamic(IFormatterResolver resolver, Type type) { }

	[Extension]
	public static IMessagePackFormatter<T> GetFormatterWithVerify(IFormatterResolver resolver) { }

}

