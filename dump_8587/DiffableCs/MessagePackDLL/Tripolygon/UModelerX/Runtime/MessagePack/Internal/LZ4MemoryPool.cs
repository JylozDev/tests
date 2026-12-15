namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal static class LZ4MemoryPool
{
	[ThreadStatic]
	private static Byte[] lz4buffer; //Field offset: 0x80000000

	public static Byte[] GetBuffer() { }

}

