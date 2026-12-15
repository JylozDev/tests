namespace CommunityToolkit.HighPerformance.Memory.Views;

internal sealed class MemoryDebugView2D
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly T[2] <Items>k__BackingField; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public T[2] Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MemoryDebugView2D`1(Memory2D<T> memory) { }

	public MemoryDebugView2D`1(ReadOnlyMemory2D<T> memory) { }

	public MemoryDebugView2D`1(Span2D<T> span) { }

	public MemoryDebugView2D`1(ReadOnlySpan2D<T> span) { }

	[CompilerGenerated]
	public T[2] get_Items() { }

}

