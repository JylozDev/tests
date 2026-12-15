namespace CommunityToolkit.HighPerformance.Buffers.Views;

internal sealed class MemoryDebugView
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly T[] <Items>k__BackingField; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public T[] Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MemoryDebugView`1(ArrayPoolBufferWriter<T> arrayPoolBufferWriter) { }

	public MemoryDebugView`1(MemoryBufferWriter<T> memoryBufferWriter) { }

	public MemoryDebugView`1(MemoryOwner<T> memoryOwner) { }

	public MemoryDebugView`1(SpanOwner<T> spanOwner) { }

	[CompilerGenerated]
	public T[] get_Items() { }

}

