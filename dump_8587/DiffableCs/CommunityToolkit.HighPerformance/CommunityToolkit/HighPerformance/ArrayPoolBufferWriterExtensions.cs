namespace CommunityToolkit.HighPerformance;

[Extension]
public static class ArrayPoolBufferWriterExtensions
{

	[Extension]
	[NullableContext(1)]
	public static Stream AsStream(ArrayPoolBufferWriter<Byte> writer) { }

}

