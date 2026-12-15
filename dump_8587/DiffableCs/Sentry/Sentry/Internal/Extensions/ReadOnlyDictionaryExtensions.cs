namespace Sentry.Internal.Extensions;

[Extension]
internal static class ReadOnlyDictionaryExtensions
{

	[Extension]
	[NullableContext(1)]
	public static TValue TryGetValue(IReadOnlyDictionary<TKey, Object> dictionary, TKey key) { }

}

