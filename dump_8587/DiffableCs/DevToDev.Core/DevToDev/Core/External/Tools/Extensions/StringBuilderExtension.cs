namespace DevToDev.Core.External.Tools.Extensions;

[Extension]
internal static class StringBuilderExtension
{

	[Extension]
	public static void AppendIfNotDefault(StringBuilder stringBuilder, long checking, string append) { }

	[Extension]
	public static void AppendIfNotDefault(StringBuilder stringBuilder, double checking, string append) { }

	[Extension]
	public static void AppendIfNotNull(StringBuilder stringBuilder, Nullable<T> checking, string append) { }

	[Extension]
	public static void AppendIfNotNullOrEmpty(StringBuilder stringBuilder, string checking, string append) { }

}

