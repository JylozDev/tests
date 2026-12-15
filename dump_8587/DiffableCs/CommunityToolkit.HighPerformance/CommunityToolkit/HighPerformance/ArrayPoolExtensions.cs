namespace CommunityToolkit.HighPerformance;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class ArrayPoolExtensions
{

	[Extension]
	public static void EnsureCapacity(ArrayPool<T> pool, ref T[] array, int capacity, bool clearArray = false) { }

	[Extension]
	public static void Resize(ArrayPool<T> pool, ref T[] array, int newSize, bool clearArray = false) { }

	private static void ThrowArgumentOutOfRangeExceptionForNegativeArrayCapacity() { }

}

