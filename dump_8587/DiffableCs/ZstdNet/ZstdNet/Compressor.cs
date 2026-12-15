namespace ZstdNet;

public class Compressor : IDisposable
{
	public readonly CompressionOptions Options; //Field offset: 0x10
	private IntPtr cctx; //Field offset: 0x18

	public Compressor() { }

	public Compressor(CompressionOptions options) { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public static int GetCompressBound(int size) { }

	public static ulong GetCompressBoundLong(ulong size) { }

	public Byte[] Wrap(Byte[] src) { }

	public Byte[] Wrap(ArraySegment<Byte> src) { }

	public Byte[] Wrap(ReadOnlySpan<Byte> src) { }

	public int Wrap(Byte[] src, Byte[] dst, int offset) { }

	public int Wrap(ArraySegment<Byte> src, Byte[] dst, int offset) { }

	public int Wrap(ReadOnlySpan<Byte> src, Byte[] dst, int offset) { }

	public int Wrap(ReadOnlySpan<Byte> src, Span<Byte> dst) { }

}

