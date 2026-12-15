namespace DevToDev.Migration.Gzip;

internal sealed class ZlibCodec
{
	internal uint _Adler32; //Field offset: 0x10
	public int AvailableBytesIn; //Field offset: 0x14
	public int AvailableBytesOut; //Field offset: 0x18
	public CompressionLevel CompressLevel; //Field offset: 0x1C
	internal DeflateManager dstate; //Field offset: 0x20
	public Byte[] InputBuffer; //Field offset: 0x28
	internal InflateManager istate; //Field offset: 0x30
	public string Message; //Field offset: 0x38
	public int NextIn; //Field offset: 0x40
	public int NextOut; //Field offset: 0x44
	public Byte[] OutputBuffer; //Field offset: 0x48
	public CompressionStrategy Strategy; //Field offset: 0x50
	public long TotalBytesIn; //Field offset: 0x58
	public long TotalBytesOut; //Field offset: 0x60
	public int WindowBits; //Field offset: 0x68

	public int Adler32
	{
		 get { } //Length: 95
	}

	public ZlibCodec() { }

	public ZlibCodec(CompressionMode mode) { }

	private int _InternalInitializeDeflate(bool wantRfc1950Header) { }

	public int Deflate(FlushType flush) { }

	public int EndDeflate() { }

	public int EndInflate() { }

	internal void flush_pending() { }

	public int get_Adler32() { }

	public int Inflate(FlushType flush) { }

	public int InitializeDeflate(CompressionLevel level, int bits, bool wantRfc1950Header) { }

	public int InitializeDeflate(CompressionLevel level, int bits) { }

	public int InitializeDeflate(CompressionLevel level, bool wantRfc1950Header) { }

	public int InitializeDeflate(CompressionLevel level) { }

	public int InitializeDeflate() { }

	public int InitializeInflate(int windowBits, bool expectRfc1950Header) { }

	public int InitializeInflate(int windowBits) { }

	public int InitializeInflate(bool expectRfc1950Header) { }

	public int InitializeInflate() { }

	internal int read_buf(Byte[] buf, int start, int size) { }

	public void ResetDeflate() { }

	public int SetDeflateParams(CompressionLevel level, CompressionStrategy strategy) { }

	public int SetDictionary(Byte[] dictionary) { }

	public int SyncInflate() { }

}

