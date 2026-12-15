namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableStack
{

	public static ImmutableStack<T> Create() { }

	public static ImmutableStack<T> Create(T item) { }

	public static ImmutableStack<T> Create(T[] items) { }

	public static ImmutableStack<T> CreateRange(IEnumerable<T> items) { }

	[Extension]
	public static IImmutableStack<T> Pop(IImmutableStack<T> stack, out T value) { }

}

