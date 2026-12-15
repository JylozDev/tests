namespace System.Collections.Immutable;

[Extension]
internal static class ImmutableCollectionsPolyfill
{

	[Extension]
	[NullableContext(1)]
	internal static ImmutableArray<T> DrainToImmutable(Builder<T> builder) { }

}

