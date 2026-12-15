namespace ZstdNet;

internal static class ExternMethods
{
	public struct ZSTD_bounds
	{
		public UIntPtr error; //Field offset: 0x0
		public int lowerBound; //Field offset: 0x8
		public int upperBound; //Field offset: 0xC

	}

	public struct ZSTD_Buffer
	{
		public IntPtr buffer; //Field offset: 0x0
		public UIntPtr size; //Field offset: 0x8
		public UIntPtr pos; //Field offset: 0x10

		public bool IsFullyConsumed
		{
			 get { } //Length: 55
		}

		public ZSTD_Buffer(UIntPtr pos, UIntPtr size) { }

		public bool get_IsFullyConsumed() { }

	}

	internal enum ZSTD_EndDirective : int
	{
		ZSTD_e_continue = 0,
		ZSTD_e_flush = 1,
		ZSTD_e_end = 2,
	}

	internal enum ZSTD_ResetDirective : int
	{
		ZSTD_reset_session_only = 1,
		ZSTD_reset_parameters = 2,
		ZSTD_reset_session_and_parameters = 3,
	}

	private const string DllName = "libzstd"; //Field offset: 0x0
	public const ulong ZSTD_CONTENTSIZE_UNKNOWN = 18446744073709551615; //Field offset: 0x0
	public const ulong ZSTD_CONTENTSIZE_ERROR = 18446744073709551614; //Field offset: 0x0

	public static IntPtr ZDICT_getErrorName(UIntPtr code) { }

	public static uint ZDICT_isError(UIntPtr code) { }

	public static UIntPtr ZDICT_trainFromBuffer(Byte[] dictBuffer, UIntPtr dictBufferCapacity, Byte[] samplesBuffer, UIntPtr[] samplesSizes, uint nbSamples) { }

	public static UIntPtr ZSTD_CCtx_refCDict(IntPtr cctx, IntPtr cdict) { }

	public static UIntPtr ZSTD_CCtx_reset(IntPtr cctx, ZSTD_ResetDirective reset) { }

	public static UIntPtr ZSTD_CCtx_setParameter(IntPtr cctx, ZSTD_cParameter param, int value) { }

	public static UIntPtr ZSTD_compress_usingCDict(IntPtr cctx, Span<Byte> dst, UIntPtr dstCapacity, ReadOnlySpan<Byte> src, UIntPtr srcSize, IntPtr cdict) { }

	public static UIntPtr ZSTD_compress_usingCDict(IntPtr cctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize, IntPtr cdict) { }

	public static UIntPtr ZSTD_compress_usingCDict(IntPtr cctx, IntPtr dst, UIntPtr dstCapacity, IntPtr src, UIntPtr srcSize, IntPtr cdict) { }

	public static UIntPtr ZSTD_compress2(IntPtr ctx, Span<Byte> dst, UIntPtr dstCapacity, ReadOnlySpan<Byte> src, UIntPtr srcSize) { }

	public static UIntPtr ZSTD_compress2(IntPtr ctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize) { }

	public static UIntPtr ZSTD_compressBound(UIntPtr srcSize) { }

	public static UIntPtr ZSTD_compressCCtx(IntPtr ctx, IntPtr dst, UIntPtr dstCapacity, IntPtr src, UIntPtr srcSize, int compressionLevel) { }

	public static UIntPtr ZSTD_compressCCtx(IntPtr ctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize, int compressionLevel) { }

	public static UIntPtr ZSTD_compressCCtx(IntPtr ctx, Span<Byte> dst, UIntPtr dstCapacity, ReadOnlySpan<Byte> src, UIntPtr srcSize, int compressionLevel) { }

	public static UIntPtr ZSTD_compressStream(IntPtr zcs, ref ZSTD_Buffer output, ref ZSTD_Buffer input) { }

	public static UIntPtr ZSTD_compressStream2(IntPtr zcs, ref ZSTD_Buffer output, ref ZSTD_Buffer input, ZSTD_EndDirective endOp) { }

	public static ZSTD_bounds ZSTD_cParam_getBounds(ZSTD_cParameter cParam) { }

	public static IntPtr ZSTD_createCCtx() { }

	public static IntPtr ZSTD_createCDict(Byte[] dict, UIntPtr dictSize, int compressionLevel) { }

	public static IntPtr ZSTD_createCStream() { }

	public static IntPtr ZSTD_createDCtx() { }

	public static IntPtr ZSTD_createDDict(Byte[] dict, UIntPtr dictSize) { }

	public static IntPtr ZSTD_createDStream() { }

	public static UIntPtr ZSTD_CStreamInSize() { }

	public static UIntPtr ZSTD_CStreamOutSize() { }

	public static UIntPtr ZSTD_DCtx_refDDict(IntPtr cctx, IntPtr cdict) { }

	public static UIntPtr ZSTD_DCtx_reset(IntPtr dctx, ZSTD_ResetDirective reset) { }

	public static UIntPtr ZSTD_DCtx_setParameter(IntPtr dctx, ZSTD_dParameter param, int value) { }

	public static UIntPtr ZSTD_decompress_usingDDict(IntPtr dctx, Span<Byte> dst, UIntPtr dstCapacity, ReadOnlySpan<Byte> src, UIntPtr srcSize, IntPtr ddict) { }

	public static UIntPtr ZSTD_decompress_usingDDict(IntPtr dctx, IntPtr dst, UIntPtr dstCapacity, IntPtr src, UIntPtr srcSize, IntPtr ddict) { }

	public static UIntPtr ZSTD_decompress_usingDDict(IntPtr dctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize, IntPtr ddict) { }

	public static UIntPtr ZSTD_decompressDCtx(IntPtr ctx, IntPtr dst, UIntPtr dstCapacity, IntPtr src, UIntPtr srcSize) { }

	public static UIntPtr ZSTD_decompressDCtx(IntPtr ctx, ref byte dst, UIntPtr dstCapacity, ref byte src, UIntPtr srcSize) { }

	public static UIntPtr ZSTD_decompressDCtx(IntPtr ctx, Span<Byte> dst, UIntPtr dstCapacity, ReadOnlySpan<Byte> src, UIntPtr srcSize) { }

	public static UIntPtr ZSTD_decompressStream(IntPtr zds, ref ZSTD_Buffer output, ref ZSTD_Buffer input) { }

	public static ZSTD_bounds ZSTD_dParam_getBounds(ZSTD_dParameter dParam) { }

	public static UIntPtr ZSTD_DStreamInSize() { }

	public static UIntPtr ZSTD_DStreamOutSize() { }

	public static UIntPtr ZSTD_endStream(IntPtr zcs, ref ZSTD_Buffer output) { }

	public static UIntPtr ZSTD_flushStream(IntPtr zcs, ref ZSTD_Buffer output) { }

	public static UIntPtr ZSTD_freeCCtx(IntPtr cctx) { }

	public static UIntPtr ZSTD_freeCDict(IntPtr cdict) { }

	public static UIntPtr ZSTD_freeCStream(IntPtr zcs) { }

	public static UIntPtr ZSTD_freeDCtx(IntPtr cctx) { }

	public static UIntPtr ZSTD_freeDDict(IntPtr ddict) { }

	public static UIntPtr ZSTD_freeDStream(IntPtr zds) { }

	public static ulong ZSTD_getDecompressedSize(IntPtr src, UIntPtr srcSize) { }

	public static IntPtr ZSTD_getErrorName(UIntPtr code) { }

	public static ulong ZSTD_getFrameContentSize(IntPtr src, UIntPtr srcSize) { }

	public static ulong ZSTD_getFrameContentSize(ReadOnlySpan<Byte> src, UIntPtr srcSize) { }

	public static ulong ZSTD_getFrameContentSize(ref byte src, UIntPtr srcSize) { }

	public static UIntPtr ZSTD_initCStream(IntPtr zcs, int compressionLevel) { }

	public static UIntPtr ZSTD_initCStream_usingCDict(IntPtr zds, IntPtr dict) { }

	public static UIntPtr ZSTD_initDStream(IntPtr zds) { }

	public static UIntPtr ZSTD_initDStream_usingDDict(IntPtr zds, IntPtr dict) { }

	public static uint ZSTD_isError(UIntPtr code) { }

	public static int ZSTD_maxCLevel() { }

	public static int ZSTD_minCLevel() { }

}

