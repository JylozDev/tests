namespace ZstdNet;

public class Decompressor : IDisposable
{
	public readonly DecompressionOptions Options; //Field offset: 0x10
	private IntPtr dctx; //Field offset: 0x18

	public Decompressor() { }

	public Decompressor(DecompressionOptions options) { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public static ulong GetDecompressedSize(Byte[] src) { }

	public static ulong GetDecompressedSize(ArraySegment<Byte> src) { }

	public static ulong GetDecompressedSize(ReadOnlySpan<Byte> src) { }

	public Byte[] Unwrap(Byte[] src, int maxDecompressedSize = 2147483647) { }

	public Byte[] Unwrap(ArraySegment<Byte> src, int maxDecompressedSize = 2147483647) { }

	public Byte[] Unwrap(ReadOnlySpan<Byte> src, int maxDecompressedSize = 2147483647) { }

	public int Unwrap(Byte[] src, Byte[] dst, int offset, bool bufferSizePrecheck = true) { }

	public int Unwrap(ArraySegment<Byte> src, Byte[] dst, int offset, bool bufferSizePrecheck = true) { }

	public int Unwrap(ReadOnlySpan<Byte> src, Byte[] dst, int offset, bool bufferSizePrecheck = true) { }

	public int Unwrap(ReadOnlySpan<Byte> src, Span<Byte> dst, bool bufferSizePrecheck = true) { }

}

