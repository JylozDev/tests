namespace Sentry;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class HttpStatusCodeRangeExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public int statusCode; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal bool <ContainsStatusCode>b__0(HttpStatusCodeRange range) { }

	}


	[Extension]
	internal static bool ContainsStatusCode(IEnumerable<HttpStatusCodeRange> ranges, int statusCode) { }

	[Extension]
	internal static bool ContainsStatusCode(IEnumerable<HttpStatusCodeRange> ranges, HttpStatusCode statusCode) { }

}

