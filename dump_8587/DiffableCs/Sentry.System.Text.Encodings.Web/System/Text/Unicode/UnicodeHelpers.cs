namespace System.Text.Unicode;

internal static class UnicodeHelpers
{
	internal const int UNICODE_LAST_CODEPOINT = 1114111; //Field offset: 0x0

	private static ReadOnlySpan<Byte> DefinedCharsBitmapSpan
	{
		private get { } //Length: 76
	}

	private static ReadOnlySpan<Byte> get_DefinedCharsBitmapSpan() { }

	internal static ReadOnlySpan<Byte> GetDefinedBmpCodePointsBitmapLittleEndian() { }

	internal static void GetUtf16SurrogatePairFromAstralScalarValue(uint scalar, out char highSurrogate, out char lowSurrogate) { }

	internal static int GetUtf8RepresentationForScalarValue(uint scalar) { }

	internal static bool IsSupplementaryCodePoint(int scalar) { }

}

