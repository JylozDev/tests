//Type is in global namespace

[Extension]
internal static class EnumerableExtensions
{

	[Extension]
	[NullableContext(1)]
	internal static bool TryGetNonEnumeratedCount(IEnumerable<TSource> source, out int count) { }

}

