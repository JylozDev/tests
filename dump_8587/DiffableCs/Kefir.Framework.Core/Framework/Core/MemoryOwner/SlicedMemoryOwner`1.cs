namespace Framework.Core.MemoryOwner;

[Nullable(0)]
[NullableContext(1)]
public class SlicedMemoryOwner : IMemoryOwner<T>, IDisposable
{
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IMemoryOwner<T> _owner; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly Memory<T> <Memory>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public override Memory<T> Memory
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public SlicedMemoryOwner`1(IMemoryOwner<T> owner, int start) { }

	public SlicedMemoryOwner`1(IMemoryOwner<T> owner, int start, int length) { }

	private SlicedMemoryOwner`1(IMemoryOwner<T> owner, Memory<T> memory) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public override Memory<T> get_Memory() { }

}

