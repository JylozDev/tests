namespace System.Text.Json;

[Extension]
internal static class JsonReaderHelper
{
	private const string SpecialCharacters = ". '/"[]()	
\  "; //Field offset: 0x0
	public static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0
	private const ulong XorPowerOfTwoToHighByte = 283686952306184; //Field offset: 0x0

	private static JsonReaderHelper() { }

	[Extension]
	public static bool ContainsSpecialCharacters(ReadOnlySpan<Char> text) { }

	public static ValueTuple<Int32, Int32> CountNewLines(ReadOnlySpan<Byte> data) { }

	internal static string GetTextFromUtf8(ReadOnlySpan<Byte> utf8Text) { }

	public static ReadOnlySpan<Byte> GetUnescapedSpan(ReadOnlySpan<Byte> utf8Source) { }

	public static string GetUnescapedString(ReadOnlySpan<Byte> utf8Source) { }

	internal static int GetUtf8ByteCount(ReadOnlySpan<Char> text) { }

	internal static int GetUtf8FromText(ReadOnlySpan<Char> text, Span<Byte> dest) { }

	[Extension]
	public static int IndexOfQuoteOrAnyControlOrBackSlash(ReadOnlySpan<Byte> span) { }

	public static bool IsHexDigit(byte nextByte) { }

	public static bool IsTokenTypePrimitive(JsonTokenType tokenType) { }

	private static int LocateFirstFoundByte(Vector<Byte> match) { }

	private static int LocateFirstFoundByte(ulong match) { }

	[Extension]
	internal static JsonValueKind ToValueKind(JsonTokenType tokenType) { }

	public static int TranscodeHelper(ReadOnlySpan<Byte> utf8Unescaped, Span<Char> destination) { }

	public static string TranscodeHelper(ReadOnlySpan<Byte> utf8Unescaped) { }

	public static bool TryDecodeBase64(ReadOnlySpan<Byte> utf8Unescaped, out Byte[] bytes) { }

	public static bool TryDecodeBase64InPlace(Span<Byte> utf8Unescaped, out Byte[] bytes) { }

	private static bool TryEncodeToUtf8Bytes(uint scalar, Span<Byte> utf8Destination, out int bytesWritten) { }

	public static bool TryGetEscapedDateTime(ReadOnlySpan<Byte> source, out DateTime value) { }

	public static bool TryGetEscapedDateTimeOffset(ReadOnlySpan<Byte> source, out DateTimeOffset value) { }

	public static bool TryGetEscapedGuid(ReadOnlySpan<Byte> source, out Guid value) { }

	public static bool TryGetFloatingPointConstant(ReadOnlySpan<Byte> span, out double value) { }

	public static bool TryGetFloatingPointConstant(ReadOnlySpan<Byte> span, out float value) { }

	public static bool TryGetUnescapedBase64Bytes(ReadOnlySpan<Byte> utf8Source, out Byte[] bytes) { }

	internal static bool TryUnescape(ReadOnlySpan<Byte> source, Span<Byte> destination, out int written) { }

	private static bool TryUnescape(ReadOnlySpan<Byte> source, Span<Byte> destination, int idx, out int written) { }

	internal static void Unescape(ReadOnlySpan<Byte> source, Span<Byte> destination, out int written) { }

	internal static void Unescape(ReadOnlySpan<Byte> source, Span<Byte> destination, int idx, out int written) { }

	public static bool UnescapeAndCompare(ReadOnlySpan<Byte> utf8Source, ReadOnlySpan<Byte> other) { }

	public static bool UnescapeAndCompare(ReadOnlySequence<Byte> utf8Source, ReadOnlySpan<Byte> other) { }

	public static void ValidateUtf8(ReadOnlySpan<Byte> utf8Buffer) { }

}

