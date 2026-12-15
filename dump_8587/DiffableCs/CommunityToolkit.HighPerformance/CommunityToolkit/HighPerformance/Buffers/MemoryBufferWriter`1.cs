namespace CommunityToolkit.HighPerformance.Buffers;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
public sealed class MemoryBufferWriter : IBuffer<T>, IBufferWriter<T>
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private readonly Memory<T> memory; //Field offset: 0x0
	private int index; //Field offset: 0x0

	public override int Capacity
	{
		 get { } //Length: 28
	}

	public override int FreeCapacity
	{
		 get { } //Length: 46
	}

	public override int WrittenCount
	{
		 get { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public override ReadOnlyMemory<T> WrittenMemory
	{
		 get { } //Length: 130
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public override ReadOnlySpan<T> WrittenSpan
	{
		 get { } //Length: 180
	}

	public MemoryBufferWriter`1(Memory<T> memory) { }

	public override void Advance(int count) { }

	public override void Clear() { }

	public override int get_Capacity() { }

	public override int get_FreeCapacity() { }

	public override int get_WrittenCount() { }

	public override ReadOnlyMemory<T> get_WrittenMemory() { }

	public override ReadOnlySpan<T> get_WrittenSpan() { }

	public override Memory<T> GetMemory(int sizeHint = 0) { }

	public override Span<T> GetSpan(int sizeHint = 0) { }

	private static void ThrowArgumentExceptionForAdvancedTooFar() { }

	private static void ThrowArgumentExceptionForCapacityExceeded() { }

	private static void ThrowArgumentOutOfRangeExceptionForNegativeCount() { }

	private static void ThrowArgumentOutOfRangeExceptionForNegativeSizeHint() { }

	[NullableContext(1)]
	public virtual string ToString() { }

	private void ValidateSizeHint(int sizeHint) { }

}

