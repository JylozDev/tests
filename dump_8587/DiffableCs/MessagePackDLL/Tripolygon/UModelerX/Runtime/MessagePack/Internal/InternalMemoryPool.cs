namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal static class InternalMemoryPool
{
	[ThreadStatic]
	private static Byte[] buffer; //Field offset: 0x80000000

	public static Byte[] GetBuffer() { }

}

