namespace Framework.Core.MemoryOwner;

public class ArrayMemoryOwner : IMemoryOwner<T>, IDisposable
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly Memory<T> <Memory>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public override Memory<T> Memory
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[NullableContext(1)]
	public ArrayMemoryOwner`1(T[] array) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public override Memory<T> get_Memory() { }

}

