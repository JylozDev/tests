namespace CommunityToolkit.HighPerformance;

[Extension]
public static class ReadOnlyMemoryExtensions
{

	[CompilerGenerated]
	internal static ReadOnlyMemory<TTo> <Cast>g__ThrowArgumentExceptionForUnsupportedMemory|3_0() { }

	[Extension]
	public static ReadOnlyMemory<Byte> AsBytes(ReadOnlyMemory<T> memory) { }

	[Extension]
	[NullableContext(2)]
	public static ReadOnlyMemory2D<T> AsMemory2D(ReadOnlyMemory<T> memory, int height, int width) { }

	[Extension]
	[NullableContext(2)]
	public static ReadOnlyMemory2D<T> AsMemory2D(ReadOnlyMemory<T> memory, int offset, int height, int width, int pitch) { }

	[Extension]
	public static Stream AsStream(ReadOnlyMemory<Byte> memory) { }

	[Extension]
	public static ReadOnlyMemory<TTo> Cast(ReadOnlyMemory<TFrom> memory) { }

}

