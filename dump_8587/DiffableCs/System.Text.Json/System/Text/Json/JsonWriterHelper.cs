namespace System.Text.Json;

internal static class JsonWriterHelper
{
	public sealed class WriteCallback : MulticastDelegate
	{

		public WriteCallback`1(object object, IntPtr method) { }

		public override T Invoke(ReadOnlySpan<Byte> serializedValue) { }

	}

	private static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0
	private static readonly StandardFormat s_dateTimeStandardFormat; //Field offset: 0x8
	private static readonly StandardFormat s_hexStandardFormat; //Field offset: 0xA

	private static ReadOnlySpan<Byte> AllowList
	{
		private get { } //Length: 76
	}

	private static JsonWriterHelper() { }

	private static void EscapeNextBytes(byte value, Span<Byte> destination, ref int written) { }

	private static void EscapeNextChars(char value, Span<Char> destination, ref int written) { }

	public static void EscapeString(ReadOnlySpan<Char> value, Span<Char> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int consumed, out int written, bool isFinalBlock = true) { }

	public static void EscapeString(ReadOnlySpan<Char> value, Span<Char> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written) { }

	private static void EscapeString(ReadOnlySpan<Char> value, Span<Char> destination, JavaScriptEncoder encoder, ref int consumed, ref int written, bool isFinalBlock) { }

	public static void EscapeString(ReadOnlySpan<Byte> value, Span<Byte> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int consumed, out int written, bool isFinalBlock = true) { }

	public static void EscapeString(ReadOnlySpan<Byte> value, Span<Byte> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written) { }

	private static void EscapeString(ReadOnlySpan<Byte> value, Span<Byte> destination, JavaScriptEncoder encoder, ref int consumed, ref int written, bool isFinalBlock) { }

	private static ReadOnlySpan<Byte> get_AllowList() { }

	public static int GetMaxEscapedLength(int textLength, int firstIndexToEscape) { }

	private static bool IsAsciiValue(char value) { }

	private static bool IsAsciiValue(byte value) { }

	private static bool NeedsEscaping(byte value) { }

	public static int NeedsEscaping(ReadOnlySpan<Byte> value, JavaScriptEncoder encoder) { }

	public static int NeedsEscaping(ReadOnlySpan<Char> value, JavaScriptEncoder encoder) { }

	private static bool NeedsEscapingNoBoundsCheck(char value) { }

	internal static OperationStatus ToUtf8(ReadOnlySpan<Char> source, Span<Byte> destination, out int written) { }

	public static void TrimDateTimeOffset(Span<Byte> buffer, out int bytesWritten) { }

	public static void ValidateDouble(double value) { }

	public static void ValidateIndentCharacter(char value) { }

	public static void ValidateIndentSize(int value) { }

	public static void ValidateNewLine(string value) { }

	internal static void ValidateNumber(ReadOnlySpan<Byte> utf8FormattedNumber) { }

	public static void ValidateProperty(ReadOnlySpan<Char> propertyName) { }

	public static void ValidateProperty(ReadOnlySpan<Byte> propertyName) { }

	public static void ValidateSingle(float value) { }

	public static void ValidateValue(ReadOnlySpan<Byte> value) { }

	public static void ValidateValue(ReadOnlySpan<Char> value) { }

	public static void WriteDateTimeOffsetTrimmed(Span<Byte> buffer, DateTimeOffset value, out int bytesWritten) { }

	public static void WriteDateTimeTrimmed(Span<Byte> buffer, DateTime value, out int bytesWritten) { }

	private static int WriteHex(int value, Span<Char> destination, int written) { }

	public static void WriteIndentation(Span<Byte> buffer, int indent, byte indentByte) { }

	internal static T WriteString(ReadOnlySpan<Byte> utf8Value, WriteCallback<T> writeCallback) { }

}

