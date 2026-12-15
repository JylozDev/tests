namespace Framework.Core.BinaryStream;

[Nullable(0)]
[NullableContext(1)]
public static class BinaryStreamUtil
{
	public const int BitsBufferSizeInBytes = 8; //Field offset: 0x0
	public const int BitsInByteCount = 8; //Field offset: 0x0
	public const int BitsForByteShift = 3; //Field offset: 0x0
	public const int BitsBufferSize = 64; //Field offset: 0x0
	public const int FloatBitCount = 32; //Field offset: 0x0
	public const int DoubleBitCount = 64; //Field offset: 0x0
	public static readonly Encoding StringEncoding; //Field offset: 0x0
	public const int MaxBytesLength = 2147483647; //Field offset: 0x0
	public const int MaxStringLength = 536870911; //Field offset: 0x0
	public const int MaxBytesPerCharacter = 4; //Field offset: 0x0
	private const ulong _tableMultiplicator = 7783611145303519083; //Field offset: 0x0
	private static readonly SByte[] _bitPatternToLog2; //Field offset: 0x8

	private static BinaryStreamUtil() { }

	public static byte BitSize(ulong v) { }

	public static byte BitSize(uint v) { }

	public static byte BitSize(ushort v) { }

	public static byte BitSize(byte v) { }

	public static ulong GetMask(int bitCount) { }

	public static int Sign_0_1(int n) { }

}

