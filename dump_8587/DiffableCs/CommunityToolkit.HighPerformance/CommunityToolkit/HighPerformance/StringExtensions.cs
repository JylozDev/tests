namespace CommunityToolkit.HighPerformance;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class StringExtensions
{

	[Extension]
	public static int Count(string text, char c) { }

	[Extension]
	public static char DangerousGetReference(string text) { }

	[Extension]
	public static char DangerousGetReferenceAt(string text, int i) { }

	[Extension]
	[NullableContext(0)]
	public static ReadOnlySpanEnumerable<Char> Enumerate(string text) { }

	[Extension]
	public static int GetDjb2HashCode(string text) { }

	[Extension]
	[NullableContext(0)]
	public static ReadOnlySpanTokenizer<Char> Tokenize(string text, char separator) { }

}

