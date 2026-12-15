namespace CommunityToolkit.HighPerformance;

[Extension]
public static class MemoryExtensions
{

	[Extension]
	public static Memory<Byte> AsBytes(Memory<T> memory) { }

	[Extension]
	[NullableContext(2)]
	public static Memory2D<T> AsMemory2D(Memory<T> memory, int height, int width) { }

	[Extension]
	[NullableContext(2)]
	public static Memory2D<T> AsMemory2D(Memory<T> memory, int offset, int height, int width, int pitch) { }

	[Extension]
	public static Stream AsStream(Memory<Byte> memory) { }

	[Extension]
	public static Memory<TTo> Cast(Memory<TFrom> memory) { }

}

