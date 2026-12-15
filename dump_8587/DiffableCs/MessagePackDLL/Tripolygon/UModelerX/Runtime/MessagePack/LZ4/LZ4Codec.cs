namespace Tripolygon.UModelerX.Runtime.MessagePack.LZ4;

public static class LZ4Codec
{
	public static class HashTablePool
	{
		[ThreadStatic]
		private static UInt16[] ushortPool; //Field offset: 0x80000000
		[ThreadStatic]
		private static UInt32[] uintPool; //Field offset: 0x80000008
		[ThreadStatic]
		private static Int32[] intPool; //Field offset: 0x80000010

		public static Int32[] GetIntHashTablePool() { }

		public static UInt32[] GetUIntHashTablePool() { }

		public static UInt16[] GetUShortHashTablePool() { }

	}

	private const int MEMORY_USAGE = 12; //Field offset: 0x0
	private const int MAX_NB_ATTEMPTS = 256; //Field offset: 0x0
	private static readonly Int32[] DECODER_TABLE_32; //Field offset: 0x0
	private const int HASHHC_ADJUST = 17; //Field offset: 0x0
	private const int HASHHC_TABLESIZE = 32768; //Field offset: 0x0
	private const int HASHHC_LOG = 15; //Field offset: 0x0
	private const int HASH64K_ADJUST = 21; //Field offset: 0x0
	private const int HASH64K_TABLESIZE = 2048; //Field offset: 0x0
	private const int HASH64K_LOG = 11; //Field offset: 0x0
	private const int HASH_ADJUST = 22; //Field offset: 0x0
	private const int HASH_TABLESIZE = 1024; //Field offset: 0x0
	private const int HASH_LOG = 10; //Field offset: 0x0
	private const int LZ4_64KLIMIT = 65547; //Field offset: 0x0
	private const int OPTIMAL_ML = 18; //Field offset: 0x0
	private const int STEPSIZE_64 = 8; //Field offset: 0x0
	private const int STEPSIZE_32 = 4; //Field offset: 0x0
	private const int RUN_BITS = 4; //Field offset: 0x0
	private const int NOTCOMPRESSIBLE_DETECTIONLEVEL = 6; //Field offset: 0x0
	private const int MINMATCH = 4; //Field offset: 0x0
	private const int SKIPSTRENGTH = 6; //Field offset: 0x0
	private const int COPYLENGTH = 8; //Field offset: 0x0
	private const int RUN_MASK = 15; //Field offset: 0x0
	private const int MFLIMIT = 12; //Field offset: 0x0
	private const int LASTLITERALS = 5; //Field offset: 0x0
	private const int MAXD_LOG = 16; //Field offset: 0x0
	private const int MAXD = 65536; //Field offset: 0x0
	private const int MAXD_MASK = 65535; //Field offset: 0x0
	private const int MAX_DISTANCE = 65535; //Field offset: 0x0
	private const int ML_BITS = 4; //Field offset: 0x0
	private const int ML_MASK = 15; //Field offset: 0x0
	private const int MINLENGTH = 13; //Field offset: 0x0
	private const int BLOCK_COPY_LIMIT = 16; //Field offset: 0x0
	private static readonly Int32[] DECODER_TABLE_64; //Field offset: 0x8
	private static readonly Int32[] DEBRUIJN_TABLE_32; //Field offset: 0x10
	private static readonly Int32[] DEBRUIJN_TABLE_64; //Field offset: 0x18

	private static LZ4Codec() { }

	[Conditional("DEBUG")]
	private static void Assert(bool condition, string errorMessage) { }

	private static void BlockCopy(Byte[] src, int src_0, Byte[] dst, int dst_0, int len) { }

	internal static void CheckArguments(Byte[] input, int inputOffset, int inputLength, Byte[] output, int outputOffset, int outputLength) { }

	private static void Copy4(Byte[] buf, int src, int dst) { }

	private static void Copy8(Byte[] buf, int src, int dst) { }

	public static int Decode(Byte[] input, int inputOffset, int inputLength, Byte[] output, int outputOffset, int outputLength) { }

	public static int Decode32Safe(Byte[] input, int inputOffset, int inputLength, Byte[] output, int outputOffset, int outputLength) { }

	public static int Decode64Safe(Byte[] input, int inputOffset, int inputLength, Byte[] output, int outputOffset, int outputLength) { }

	public static int Encode(Byte[] input, int inputOffset, int inputLength, Byte[] output, int outputOffset, int outputLength) { }

	public static int Encode32Safe(Byte[] input, int inputOffset, int inputLength, Byte[] output, int outputOffset, int outputLength) { }

	public static int Encode64Safe(Byte[] input, int inputOffset, int inputLength, Byte[] output, int outputOffset, int outputLength) { }

	private static bool Equal2(Byte[] buffer, int offset1, int offset2) { }

	private static bool Equal4(Byte[] buffer, int offset1, int offset2) { }

	private static int LZ4_compress64kCtx_safe32(UInt16[] hash_table, Byte[] src, Byte[] dst, int src_0, int dst_0, int src_len, int dst_maxlen) { }

	private static int LZ4_compress64kCtx_safe64(UInt16[] hash_table, Byte[] src, Byte[] dst, int src_0, int dst_0, int src_len, int dst_maxlen) { }

	private static int LZ4_compressCtx_safe32(Int32[] hash_table, Byte[] src, Byte[] dst, int src_0, int dst_0, int src_len, int dst_maxlen) { }

	private static int LZ4_compressCtx_safe64(Int32[] hash_table, Byte[] src, Byte[] dst, int src_0, int dst_0, int src_len, int dst_maxlen) { }

	private static int LZ4_uncompress_safe32(Byte[] src, Byte[] dst, int src_0, int dst_0, int dst_len) { }

	private static int LZ4_uncompress_safe64(Byte[] src, Byte[] dst, int src_0, int dst_0, int dst_len) { }

	public static int MaximumOutputLength(int inputLength) { }

	internal static ushort Peek2(Byte[] buffer, int offset) { }

	internal static uint Peek4(Byte[] buffer, int offset) { }

	internal static void Poke2(Byte[] buffer, int offset, ushort value) { }

	private static int SecureCopy(Byte[] buffer, int src, int dst, int dst_end) { }

	private static int WildCopy(Byte[] src, int src_0, Byte[] dst, int dst_0, int dst_end) { }

	private static uint Xor4(Byte[] buffer, int offset1, int offset2) { }

	private static ulong Xor8(Byte[] buffer, int offset1, int offset2) { }

}

