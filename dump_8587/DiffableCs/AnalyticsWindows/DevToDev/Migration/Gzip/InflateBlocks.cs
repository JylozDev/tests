namespace DevToDev.Migration.Gzip;

internal sealed class InflateBlocks
{
	private enum InflateBlockMode : int
	{
		TYPE = 0,
		LENS = 1,
		STORED = 2,
		TABLE = 3,
		BTREE = 4,
		DTREE = 5,
		CODES = 6,
		DRY = 7,
		DONE = 8,
		BAD = 9,
	}

	private const int MANY = 1440; //Field offset: 0x0
	internal static readonly Int32[] border; //Field offset: 0x0
	internal ZlibCodec _codec; //Field offset: 0x10
	internal Int32[] bb; //Field offset: 0x18
	internal int bitb; //Field offset: 0x20
	internal int bitk; //Field offset: 0x24
	internal Int32[] blens; //Field offset: 0x28
	internal uint check; //Field offset: 0x30
	internal object checkfn; //Field offset: 0x38
	internal InflateCodes codes; //Field offset: 0x40
	internal int end; //Field offset: 0x48
	internal Int32[] hufts; //Field offset: 0x50
	internal int index; //Field offset: 0x58
	internal InfTree inftree; //Field offset: 0x60
	internal int last; //Field offset: 0x68
	internal int left; //Field offset: 0x6C
	private InflateBlockMode mode; //Field offset: 0x70
	internal int readAt; //Field offset: 0x74
	internal int table; //Field offset: 0x78
	internal Int32[] tb; //Field offset: 0x80
	internal Byte[] window; //Field offset: 0x88
	internal int writeAt; //Field offset: 0x90

	private static InflateBlocks() { }

	internal InflateBlocks(ZlibCodec codec, object checkfn, int w) { }

	internal int Flush(int r) { }

	internal void Free() { }

	internal int Process(int r) { }

	internal uint Reset() { }

	internal void SetDictionary(Byte[] d, int start, int n) { }

	internal int SyncPoint() { }

}

