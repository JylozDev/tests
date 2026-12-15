namespace Framework.Core.MemoryOwner;

[Nullable(0)]
[NullableContext(1)]
public class MemoryOwner : IMemoryOwner<T>, IDisposable
{
	private const int _poolCapacity = 1024; //Field offset: 0x0
	private static readonly ConcurrentQueue<MemoryOwner`1<T>> _pool; //Field offset: 0x0
	private static int _poolCount; //Field offset: 0x0
	private ArrayPool<T> _arrayPool; //Field offset: 0x0
	private T[] _array; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private Memory<T> <Memory>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public private override Memory<T> Memory
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 18
	}

	private static MemoryOwner`1() { }

	private MemoryOwner`1(T[] array, ArrayPool<T> arrayPool, int length) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public override Memory<T> get_Memory() { }

	private static void Release(MemoryOwner<T> owner) { }

	public static MemoryOwner<T> Rent(T[] array, ArrayPool<T> pool, int length) { }

	[CompilerGenerated]
	private void set_Memory(Memory<T> value) { }

}

