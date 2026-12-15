namespace System.Diagnostics;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class StringBuilderExtentions
{

	[Extension]
	public static StringBuilder AppendDemystified(StringBuilder builder, Exception exception) { }

	[Extension]
	private static void AppendInnerException(StringBuilder builder, Exception exception) { }

}

