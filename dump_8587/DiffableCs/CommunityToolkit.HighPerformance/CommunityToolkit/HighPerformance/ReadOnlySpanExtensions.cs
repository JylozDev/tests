namespace CommunityToolkit.HighPerformance;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class ReadOnlySpanExtensions
{

	[Extension]
	[NullableContext(0)]
	public static ReadOnlySpan<Byte> AsBytes(ReadOnlySpan<T> span) { }

	[Extension]
	[NullableContext(2)]
	public static ReadOnlySpan2D<T> AsSpan2D(ReadOnlySpan<T> span, int height, int width) { }

	[Extension]
	[NullableContext(2)]
	public static ReadOnlySpan2D<T> AsSpan2D(ReadOnlySpan<T> span, int offset, int height, int width, int pitch) { }

	[Extension]
	[NullableContext(0)]
	public static ReadOnlySpan<TTo> Cast(ReadOnlySpan<TFrom> span) { }

	[Extension]
	[NullableContext(2)]
	public static void CopyTo(ReadOnlySpan<T> span, RefEnumerable<T> destination) { }

	[Extension]
	public static int Count(ReadOnlySpan<T> span, T value) { }

	[Extension]
	public static T DangerousGetLookupReferenceAt(ReadOnlySpan<T> span, int i) { }

	[Extension]
	public static T DangerousGetReference(ReadOnlySpan<T> span) { }

	[Extension]
	public static T DangerousGetReferenceAt(ReadOnlySpan<T> span, int i) { }

	[Extension]
	public static T DangerousGetReferenceAt(ReadOnlySpan<T> span, IntPtr i) { }

	[Extension]
	[NullableContext(2)]
	public static ReadOnlySpanEnumerable<T> Enumerate(ReadOnlySpan<T> span) { }

	[Extension]
	public static int GetDjb2HashCode(ReadOnlySpan<T> span) { }

	[Extension]
	public static int IndexOf(ReadOnlySpan<T> span, in T value) { }

	[Extension]
	public static ReadOnlySpanTokenizer<T> Tokenize(ReadOnlySpan<T> span, T separator) { }

	[Extension]
	[NullableContext(2)]
	public static bool TryCopyTo(ReadOnlySpan<T> span, RefEnumerable<T> destination) { }

}

