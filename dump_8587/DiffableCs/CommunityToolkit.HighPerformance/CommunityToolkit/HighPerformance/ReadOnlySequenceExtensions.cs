namespace CommunityToolkit.HighPerformance;

[Extension]
public static class ReadOnlySequenceExtensions
{

	[Extension]
	public static Stream AsStream(ReadOnlySequence<Byte> sequence) { }

}

