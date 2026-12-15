namespace Sentry;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class StringOrRegexExtensions
{
	[CompilerGenerated]
	private sealed class <>c__2
	{
		[Nullable(0)]
		public static readonly <>c__2<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Predicate<T> <>9__2_0; //Field offset: 0x0

		private static <>c__2`1() { }

		public <>c__2`1() { }

		[NullableContext(0)]
		internal bool <WithConfigBinding>b__2_0(T t) { }

	}


	[Extension]
	public static bool MatchesAny(string parameter, IEnumerable<StringOrRegex> patterns, IStringOrRegexMatcher matcher) { }

	[Extension]
	public static bool MatchesSubstringOrRegex(IEnumerable<StringOrRegex> patterns, string parameter) { }

	[Extension]
	public static IList<T> WithConfigBinding(IList<T> value) { }

}

