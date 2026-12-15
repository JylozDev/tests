namespace System.Reflection;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class BlobUtilities
{
	public const int SizeOfSerializedDecimal = 13; //Field offset: 0x0
	public const int SizeOfGuid = 16; //Field offset: 0x0

	internal static int GetUserStringByteLength(int characterCount) { }

	internal static byte GetUserStringTrailingByte(string str) { }

	[NullableContext(0)]
	internal static int GetUTF8ByteCount(Char* str, int charCount, int byteLimit, out Char* remainder) { }

	[NullableContext(0)]
	internal static int GetUTF8ByteCount(Char* str, int charCount) { }

	internal static int GetUTF8ByteCount(string str) { }

	internal static bool IsHighSurrogateChar(int c) { }

	internal static bool IsLowSurrogateChar(int c) { }

	internal static bool IsSurrogateChar(int c) { }

	[NullableContext(0)]
	public static Byte[] ReadBytes(Byte* buffer, int byteCount) { }

	[NullableContext(0)]
	public static ImmutableArray<Byte> ReadImmutableBytes(Byte* buffer, int byteCount) { }

	internal static void ValidateRange(int bufferLength, int start, int byteCount, string byteCountParameterName) { }

	[Extension]
	public static void WriteByte(Byte[] buffer, int start, byte value) { }

	[Extension]
	public static void WriteBytes(Byte[] buffer, int start, byte value, int byteCount) { }

	[Extension]
	public static void WriteDecimal(Byte[] buffer, int start, decimal value) { }

	[Extension]
	public static void WriteDouble(Byte[] buffer, int start, double value) { }

	[Extension]
	public static void WriteGuid(Byte[] buffer, int start, Guid value) { }

	[Extension]
	public static void WriteSingle(Byte[] buffer, int start, float value) { }

	[Extension]
	public static void WriteUInt16(Byte[] buffer, int start, ushort value) { }

	[Extension]
	public static void WriteUInt16BE(Byte[] buffer, int start, ushort value) { }

	[Extension]
	public static void WriteUInt32(Byte[] buffer, int start, uint value) { }

	[Extension]
	public static void WriteUInt32BE(Byte[] buffer, int start, uint value) { }

	[Extension]
	public static void WriteUInt64(Byte[] buffer, int start, ulong value) { }

	[Extension]
	[NullableContext(0)]
	public static void WriteUTF8(Byte[] buffer, int start, Char* charPtr, int charCount, int byteCount, bool allowUnpairedSurrogates) { }

}

