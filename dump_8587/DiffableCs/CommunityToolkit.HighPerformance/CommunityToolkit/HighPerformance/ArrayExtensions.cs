namespace CommunityToolkit.HighPerformance;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class ArrayExtensions
{

	[Extension]
	[NullableContext(2)]
	public static Memory<T> AsMemory(T[2] array) { }

	[Extension]
	public static Memory<T> AsMemory(T[3] array, int depth) { }

	[Extension]
	[NullableContext(2)]
	public static Memory<T> AsMemory(T[3] array) { }

	[Extension]
	public static Memory2D<T> AsMemory2D(T[3] array, int depth) { }

	[Extension]
	[NullableContext(2)]
	public static Memory2D<T> AsMemory2D(T[2] array) { }

	[Extension]
	[NullableContext(2)]
	public static Memory2D<T> AsMemory2D(T[2] array, int row, int column, int height, int width) { }

	[Extension]
	public static Span<T> AsSpan(T[3] array, int depth) { }

	[Extension]
	[NullableContext(2)]
	public static Span<T> AsSpan(T[3] array) { }

	[Extension]
	[NullableContext(2)]
	public static Span<T> AsSpan(T[2] array) { }

	[Extension]
	public static Span2D<T> AsSpan2D(T[3] array, int depth) { }

	[Extension]
	[NullableContext(2)]
	public static Span2D<T> AsSpan2D(T[2] array) { }

	[Extension]
	[NullableContext(2)]
	public static Span2D<T> AsSpan2D(T[2] array, int row, int column, int height, int width) { }

	[Extension]
	public static int Count(T[3] array, T value) { }

	[Extension]
	public static int Count(T[] array, T value) { }

	[Extension]
	public static int Count(T[2] array, T value) { }

	[Extension]
	public static T DangerousGetReference(T[3] array) { }

	[Extension]
	public static T DangerousGetReference(T[] array) { }

	[Extension]
	public static T DangerousGetReference(T[2] array) { }

	[Extension]
	public static T DangerousGetReferenceAt(T[3] array, int i, int j, int k) { }

	[Extension]
	public static T DangerousGetReferenceAt(T[] array, int i) { }

	[Extension]
	public static T DangerousGetReferenceAt(T[2] array, int i, int j) { }

	[Extension]
	public static SpanEnumerable<T> Enumerate(T[] array) { }

	[Extension]
	public static RefEnumerable<T> GetColumn(T[2] array, int column) { }

	[Extension]
	public static int GetDjb2HashCode(T[3] array) { }

	[Extension]
	public static int GetDjb2HashCode(T[2] array) { }

	[Extension]
	public static int GetDjb2HashCode(T[] array) { }

	[Extension]
	public static RefEnumerable<T> GetRow(T[2] array, int row) { }

	[Extension]
	public static Memory<T> GetRowMemory(T[2] array, int row) { }

	[Extension]
	public static Span<T> GetRowSpan(T[2] array, int row) { }

	[Extension]
	public static bool IsCovariant(T[] array) { }

	[Extension]
	public static bool IsCovariant(T[2] array) { }

	[Extension]
	public static bool IsCovariant(T[3] array) { }

	private static void ThrowArgumentOutOfRangeExceptionForColumn() { }

	private static void ThrowArgumentOutOfRangeExceptionForDepth() { }

	private static void ThrowArgumentOutOfRangeExceptionForRow() { }

	private static void ThrowArrayTypeMismatchException() { }

	private static void ThrowOverflowException() { }

	[Extension]
	public static SpanTokenizer<T> Tokenize(T[] array, T separator) { }

}

