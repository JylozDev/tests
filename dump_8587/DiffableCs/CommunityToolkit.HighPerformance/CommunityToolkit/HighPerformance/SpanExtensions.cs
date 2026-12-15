namespace CommunityToolkit.HighPerformance;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SpanExtensions
{

	[Extension]
	[NullableContext(0)]
	public static Span<Byte> AsBytes(Span<T> span) { }

	[Extension]
	[NullableContext(2)]
	public static Span2D<T> AsSpan2D(Span<T> span, int height, int width) { }

	[Extension]
	[NullableContext(2)]
	public static Span2D<T> AsSpan2D(Span<T> span, int offset, int height, int width, int pitch) { }

	[Extension]
	[NullableContext(0)]
	public static Span<TTo> Cast(Span<TFrom> span) { }

	[Extension]
	[NullableContext(2)]
	public static void CopyTo(Span<T> span, RefEnumerable<T> destination) { }

	[Extension]
	public static int Count(Span<T> span, T value) { }

	[Extension]
	public static T DangerousGetReference(Span<T> span) { }

	[Extension]
	public static T DangerousGetReferenceAt(Span<T> span, int i) { }

	[Extension]
	public static T DangerousGetReferenceAt(Span<T> span, IntPtr i) { }

	[Extension]
	[NullableContext(2)]
	public static SpanEnumerable<T> Enumerate(Span<T> span) { }

	[Extension]
	public static int GetDjb2HashCode(Span<T> span) { }

	[Extension]
	public static int IndexOf(Span<T> span, in T value) { }

	[Extension]
	public static SpanTokenizer<T> Tokenize(Span<T> span, T separator) { }

	[Extension]
	[NullableContext(2)]
	public static bool TryCopyTo(Span<T> span, RefEnumerable<T> destination) { }

}

