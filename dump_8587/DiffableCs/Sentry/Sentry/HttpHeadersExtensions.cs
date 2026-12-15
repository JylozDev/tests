namespace Sentry;

[Extension]
internal static class HttpHeadersExtensions
{

	[Extension]
	[NullableContext(1)]
	internal static string GetCookies(HttpHeaders headers) { }

	[Extension]
	[NullableContext(2)]
	internal static RedactedHeaders ToRedactedHeaders(Dictionary<String, String> headers) { }

}

