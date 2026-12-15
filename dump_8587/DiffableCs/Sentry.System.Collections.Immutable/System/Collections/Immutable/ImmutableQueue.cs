namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableQueue
{

	public static ImmutableQueue<T> Create() { }

	public static ImmutableQueue<T> Create(T item) { }

	public static ImmutableQueue<T> Create(T[] items) { }

	public static ImmutableQueue<T> CreateRange(IEnumerable<T> items) { }

	[Extension]
	public static IImmutableQueue<T> Dequeue(IImmutableQueue<T> queue, out T value) { }

}

