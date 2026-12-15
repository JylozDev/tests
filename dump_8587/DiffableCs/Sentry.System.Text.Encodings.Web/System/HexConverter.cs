namespace System;

internal static class HexConverter
{
	internal enum Casing : uint
	{
		Upper = 0,
		Lower = 8224,
	}


	public static ReadOnlySpan<Byte> CharToHexLookup
	{
		 get { } //Length: 76
	}

	public static void EncodeToUtf16(ReadOnlySpan<Byte> bytes, Span<Char> chars, Casing casing = 0) { }

	public static int FromChar(int c) { }

	public static int FromLowerChar(int c) { }

	public static int FromUpperChar(int c) { }

	public static ReadOnlySpan<Byte> get_CharToHexLookup() { }

	public static bool IsHexChar(int c) { }

	public static bool IsHexLowerChar(int c) { }

	public static bool IsHexUpperChar(int c) { }

	public static void ToBytesBuffer(byte value, Span<Byte> buffer, int startingIndex = 0, Casing casing = 0) { }

	public static char ToCharLower(int value) { }

	public static void ToCharsBuffer(byte value, Span<Char> buffer, int startingIndex = 0, Casing casing = 0) { }

	public static char ToCharUpper(int value) { }

	public static string ToString(ReadOnlySpan<Byte> bytes, Casing casing = 0) { }

	public static bool TryDecodeFromUtf16(ReadOnlySpan<Char> chars, Span<Byte> bytes) { }

	public static bool TryDecodeFromUtf16(ReadOnlySpan<Char> chars, Span<Byte> bytes, out int charsProcessed) { }

}

