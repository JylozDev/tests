namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableInterlocked
{

	public static TValue AddOrUpdate(ref ImmutableDictionary<TKey, TValue>& location, TKey key, TValue addValue, Func<TKey, TValue, TValue> updateValueFactory) { }

	public static TValue AddOrUpdate(ref ImmutableDictionary<TKey, TValue>& location, TKey key, Func<TKey, TValue> addValueFactory, Func<TKey, TValue, TValue> updateValueFactory) { }

	public static void Enqueue(ref ImmutableQueue<T>& location, T value) { }

	public static TValue GetOrAdd(ref ImmutableDictionary<TKey, TValue>& location, TKey key, Func<TKey, TValue> valueFactory) { }

	public static TValue GetOrAdd(ref ImmutableDictionary<TKey, TValue>& location, TKey key, Func<TKey, TArg, TValue> valueFactory, TArg factoryArgument) { }

	public static TValue GetOrAdd(ref ImmutableDictionary<TKey, TValue>& location, TKey key, TValue value) { }

	[NullableContext(2)]
	public static ImmutableArray<T> InterlockedCompareExchange(ref ImmutableArray<T>& location, ImmutableArray<T> value, ImmutableArray<T> comparand) { }

	[NullableContext(2)]
	public static ImmutableArray<T> InterlockedExchange(ref ImmutableArray<T>& location, ImmutableArray<T> value) { }

	[NullableContext(2)]
	public static bool InterlockedInitialize(ref ImmutableArray<T>& location, ImmutableArray<T> value) { }

	public static void Push(ref ImmutableStack<T>& location, T value) { }

	public static bool TryAdd(ref ImmutableDictionary<TKey, TValue>& location, TKey key, TValue value) { }

	public static bool TryDequeue(ref ImmutableQueue<T>& location, out T value) { }

	public static bool TryPop(ref ImmutableStack<T>& location, out T value) { }

	public static bool TryRemove(ref ImmutableDictionary<TKey, TValue>& location, TKey key, out TValue value) { }

	public static bool TryUpdate(ref ImmutableDictionary<TKey, TValue>& location, TKey key, TValue newValue, TValue comparisonValue) { }

	[NullableContext(2)]
	public static bool Update(ref ImmutableArray<T>& location, Func<ImmutableArray`1<T>, TArg, ImmutableArray`1<T>> transformer, TArg transformerArgument) { }

	[NullableContext(2)]
	public static bool Update(ref ImmutableArray<T>& location, Func<ImmutableArray`1<T>, ImmutableArray`1<T>> transformer) { }

	public static bool Update(ref T location, Func<T, TArg, T> transformer, TArg transformerArgument) { }

	public static bool Update(ref T location, Func<T, T> transformer) { }

}

