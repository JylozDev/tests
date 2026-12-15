namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal sealed class BufferPool : ArrayPool<Byte>
{
	public static readonly BufferPool Default; //Field offset: 0x0

	private static BufferPool() { }

	public BufferPool(int bufferLength) { }

}

