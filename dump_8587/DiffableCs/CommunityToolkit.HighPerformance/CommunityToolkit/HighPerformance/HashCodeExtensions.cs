namespace CommunityToolkit.HighPerformance;

[Extension]
public static class HashCodeExtensions
{

	[Extension]
	[NullableContext(1)]
	public static void Add(ref HashCode hashCode, ReadOnlySpan<T> span) { }

}

