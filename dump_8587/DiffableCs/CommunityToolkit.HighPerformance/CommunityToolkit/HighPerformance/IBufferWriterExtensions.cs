namespace CommunityToolkit.HighPerformance;

[Extension]
public static class IBufferWriterExtensions
{

	[Extension]
	[NullableContext(1)]
	public static Stream AsStream(IBufferWriter<Byte> writer) { }

	private static void ThrowArgumentExceptionForEndOfBuffer() { }

	[Extension]
	public static void Write(IBufferWriter<Byte> writer, T value) { }

	[Extension]
	[NullableContext(1)]
	public static void Write(IBufferWriter<T> writer, T value) { }

	[Extension]
	public static void Write(IBufferWriter<Byte> writer, ReadOnlySpan<T> span) { }

}

