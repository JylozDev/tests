namespace System.Text.Json;

internal static class JsonWriterHelper
{
	private static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0
	public const int LastAsciiCharacter = 127; //Field offset: 0x0
	private static readonly StandardFormat s_dateTimeStandardFormat; //Field offset: 0x8
	private static readonly StandardFormat s_hexStandardFormat; //Field offset: 0xA

	private static ReadOnlySpan<Byte> AllowList
	{
		private get { } //Length: 76
	}

	private static JsonWriterHelper() { }

	private static void EscapeNextBytes(byte value, Span<Byte> destination, ref int written) { }

	private static void EscapeNextChars(char value, Span<Char> destination, ref int written) { }

	public static void EscapeString(ReadOnlySpan<Byte> value, Span<Byte> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written) { }

	private static void EscapeString(ReadOnlySpan<Byte> value, Span<Byte> destination, JavaScriptEncoder encoder, ref int written) { }

	public static void EscapeString(ReadOnlySpan<Char> value, Span<Char> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written) { }

	private static void EscapeString(ReadOnlySpan<Char> value, Span<Char> destination, JavaScriptEncoder encoder, ref int written) { }

	private static ReadOnlySpan<Byte> get_AllowList() { }

	public static int GetMaxEscapedLength(int textLength, int firstIndexToEscape) { }

	private static bool IsAsciiValue(byte value) { }

	private static bool IsAsciiValue(char value) { }

	public static bool IsValidUtf8String(ReadOnlySpan<Byte> bytes) { }

	public static int NeedsEscaping(ReadOnlySpan<Char> value, JavaScriptEncoder encoder) { }

	public static int NeedsEscaping(ReadOnlySpan<Byte> value, JavaScriptEncoder encoder) { }

	private static bool NeedsEscaping(byte value) { }

	private static bool NeedsEscapingNoBoundsCheck(char value) { }

	internal static OperationStatus ToUtf8(ReadOnlySpan<Char> source, Span<Byte> destination, out int written) { }

	public static void TrimDateTimeOffset(Span<Byte> buffer, out int bytesWritten) { }

	public static void ValidateDouble(double value) { }

	internal static void ValidateNumber(ReadOnlySpan<Byte> utf8FormattedNumber) { }

	public static void ValidateProperty(ReadOnlySpan<Char> propertyName) { }

	public static void ValidateProperty(ReadOnlySpan<Byte> propertyName) { }

	public static void ValidatePropertyAndValue(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Char> value) { }

	public static void ValidatePropertyAndValue(ReadOnlySpan<Byte> propertyName, ReadOnlySpan<Byte> value) { }

	public static void ValidatePropertyAndValue(ReadOnlySpan<Byte> propertyName, ReadOnlySpan<Char> value) { }

	public static void ValidatePropertyAndValue(ReadOnlySpan<Char> propertyName, ReadOnlySpan<Byte> value) { }

	public static void ValidatePropertyNameLength(ReadOnlySpan<Byte> propertyName) { }

	public static void ValidatePropertyNameLength(ReadOnlySpan<Char> propertyName) { }

	public static void ValidateSingle(float value) { }

	public static void ValidateValue(ReadOnlySpan<Char> value) { }

	public static void ValidateValue(ReadOnlySpan<Byte> value) { }

	public static void WriteDateTimeOffsetTrimmed(Span<Byte> buffer, DateTimeOffset value, out int bytesWritten) { }

	public static void WriteDateTimeTrimmed(Span<Byte> buffer, DateTime value, out int bytesWritten) { }

	private static int WriteHex(int value, Span<Char> destination, int written) { }

	public static void WriteIndentation(Span<Byte> buffer, int indent) { }

}

