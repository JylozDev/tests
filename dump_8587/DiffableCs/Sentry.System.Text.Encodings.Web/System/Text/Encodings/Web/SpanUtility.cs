namespace System.Text.Encodings.Web;

internal static class SpanUtility
{

	private static bool AreValidIndexAndLength(int spanRealLength, int requestedOffset, int requestedLength) { }

	public static bool IsValidIndex(ReadOnlySpan<T> span, int index) { }

	public static bool IsValidIndex(Span<T> span, int index) { }

	public static bool TryWriteBytes(Span<Byte> span, byte a, byte b, byte c, byte d) { }

	public static bool TryWriteBytes(Span<Byte> span, byte a, byte b, byte c, byte d, byte e) { }

	public static bool TryWriteBytes(Span<Byte> span, byte a, byte b, byte c, byte d, byte e, byte f) { }

	public static bool TryWriteChars(Span<Char> span, char a, char b, char c, char d) { }

	public static bool TryWriteChars(Span<Char> span, char a, char b, char c, char d, char e) { }

	public static bool TryWriteChars(Span<Char> span, char a, char b, char c, char d, char e, char f) { }

	public static bool TryWriteUInt64LittleEndian(Span<Byte> span, int offset, ulong value) { }

}

