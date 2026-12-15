namespace DevToDev.Migration.Gzip;

internal class CRC32
{
	private const int BUFFER_SIZE = 8192; //Field offset: 0x0
	private uint _register; //Field offset: 0x10
	private UInt32[] crc32Table; //Field offset: 0x18
	private readonly uint dwPolynomial; //Field offset: 0x20
	private readonly bool reverseBits; //Field offset: 0x24
	[CompilerGenerated]
	private long <TotalBytesRead>k__BackingField; //Field offset: 0x28

	public int Crc32Result
	{
		 get { } //Length: 6
	}

	public private long TotalBytesRead
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public CRC32() { }

	public CRC32(bool reverseBits) { }

	public CRC32(int polynomial, bool reverseBits) { }

	internal int _InternalComputeCrc32(uint W, byte B) { }

	public void Combine(int crc, int length) { }

	public int ComputeCrc32(int W, byte B) { }

	private void GenerateLookupTable() { }

	public int get_Crc32Result() { }

	[CompilerGenerated]
	public long get_TotalBytesRead() { }

	public int GetCrc32(Stream input) { }

	public int GetCrc32AndCopy(Stream input, Stream output) { }

	private void gf2_matrix_square(UInt32[] square, UInt32[] mat) { }

	private uint gf2_matrix_times(UInt32[] matrix, uint vec) { }

	public void Reset() { }

	private static uint ReverseBits(uint data) { }

	private static byte ReverseBits(byte data) { }

	[CompilerGenerated]
	private void set_TotalBytesRead(long value) { }

	public void SlurpBlock(Byte[] block, int offset, int count) { }

	public void UpdateCRC(byte b) { }

	public void UpdateCRC(byte b, int n) { }

}

