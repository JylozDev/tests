namespace DevToDev.Migration.Gzip;

internal class WorkItem
{
	public Byte[] buffer; //Field offset: 0x10
	public Byte[] compressed; //Field offset: 0x18
	public int compressedBytesAvailable; //Field offset: 0x20
	public ZlibCodec compressor; //Field offset: 0x28
	public int crc; //Field offset: 0x30
	public int index; //Field offset: 0x34
	public int inputBytesAvailable; //Field offset: 0x38
	public int ordinal; //Field offset: 0x3C

	public WorkItem(int size, CompressionLevel compressLevel, CompressionStrategy strategy, int ix) { }

}

