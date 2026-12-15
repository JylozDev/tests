namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal class ArrayPool
{
	private readonly int bufferLength; //Field offset: 0x0
	private readonly object gate; //Field offset: 0x0
	private int index; //Field offset: 0x0
	private T[][] buffers; //Field offset: 0x0

	public ArrayPool`1(int bufferLength) { }

	public T[] Rent() { }

	public void Return(T[] array) { }

}

