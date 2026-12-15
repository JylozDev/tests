namespace Framework.Core.Extension;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class MemoryOwnerExtension
{

	[Extension]
	public static IMemoryOwner<T> Slice(IMemoryOwner<T> owner, int start) { }

	[Extension]
	public static IMemoryOwner<T> Slice(IMemoryOwner<T> owner, int start, int length) { }

}

