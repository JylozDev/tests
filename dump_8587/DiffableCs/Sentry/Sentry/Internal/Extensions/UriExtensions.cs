namespace Sentry.Internal.Extensions;

[Extension]
internal static class UriExtensions
{

	[Extension]
	[NullableContext(1)]
	public static string HttpRequestUrl(Uri uri) { }

}

