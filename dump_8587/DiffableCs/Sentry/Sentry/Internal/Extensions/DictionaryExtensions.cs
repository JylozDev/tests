namespace Sentry.Internal.Extensions;

[Extension]
internal static class DictionaryExtensions
{

	[Extension]
	[NullableContext(1)]
	public static void AddIfNotNullOrEmpty(IDictionary<TKey, String> dictionary, TKey key, string value) { }

}

