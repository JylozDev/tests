namespace CommunityToolkit.HighPerformance;

[Extension]
public static class IMemoryOwnerExtensions
{

	[Extension]
	[NullableContext(1)]
	public static Stream AsStream(IMemoryOwner<Byte> memoryOwner) { }

}

