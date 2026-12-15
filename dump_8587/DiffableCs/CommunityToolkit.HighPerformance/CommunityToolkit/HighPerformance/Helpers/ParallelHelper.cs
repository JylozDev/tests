namespace CommunityToolkit.HighPerformance.Helpers;

public static class ParallelHelper
{
	[IsReadOnly]
	private struct Action2DInvoker
	{
		private readonly int startY; //Field offset: 0x0
		private readonly int endY; //Field offset: 0x0
		private readonly int startX; //Field offset: 0x0
		private readonly int endX; //Field offset: 0x0
		private readonly int batchHeight; //Field offset: 0x0
		private readonly TAction action; //Field offset: 0x0

		public Action2DInvoker`1(int startY, int endY, int startX, int endX, int batchHeight, in TAction action) { }

		public void Invoke(int i) { }

	}

	[IsReadOnly]
	private struct ActionInvoker
	{
		private readonly int start; //Field offset: 0x0
		private readonly int end; //Field offset: 0x0
		private readonly int batchSize; //Field offset: 0x0
		private readonly TAction action; //Field offset: 0x0

		public ActionInvoker`1(int start, int end, int batchSize, in TAction action) { }

		public void Invoke(int i) { }

	}

	[IsReadOnly]
	private struct InActionInvoker
	{
		private readonly int batchSize; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly ReadOnlyMemory<TItem> memory; //Field offset: 0x0
		private readonly TAction action; //Field offset: 0x0

		public InActionInvoker`2(int batchSize, ReadOnlyMemory<TItem> memory, in TAction action) { }

		public void Invoke(int i) { }

	}

	[IsReadOnly]
	private struct InActionInvokerWithReadOnlyMemory2D
	{
		private readonly int batchHeight; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly ReadOnlyMemory2D<TItem> memory; //Field offset: 0x0
		private readonly TAction action; //Field offset: 0x0

		public InActionInvokerWithReadOnlyMemory2D`2(int batchHeight, ReadOnlyMemory2D<TItem> memory, in TAction action) { }

		public void Invoke(int i) { }

	}

	[IsReadOnly]
	private struct RefActionInvoker
	{
		private readonly int batchSize; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly ReadOnlyMemory<TItem> memory; //Field offset: 0x0
		private readonly TAction action; //Field offset: 0x0

		public RefActionInvoker`2(int batchSize, ReadOnlyMemory<TItem> memory, in TAction action) { }

		public void Invoke(int i) { }

	}

	[IsReadOnly]
	private struct RefActionInvokerWithReadOnlyMemory2D
	{
		private readonly int batchHeight; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly Memory2D<TItem> memory; //Field offset: 0x0
		private readonly TAction action; //Field offset: 0x0

		public RefActionInvokerWithReadOnlyMemory2D`2(int batchHeight, Memory2D<TItem> memory, in TAction action) { }

		public void Invoke(int i) { }

	}


	public static void For(Range range) { }

	public static void For(Range range, int minimumActionsPerThread) { }

	public static void For(Range range, in TAction action) { }

	public static void For(Range range, in TAction action, int minimumActionsPerThread) { }

	public static void For(int start, int end) { }

	public static void For(int start, int end, int minimumActionsPerThread) { }

	public static void For(int start, int end, in TAction action) { }

	public static void For(int start, int end, in TAction action, int minimumActionsPerThread) { }

	public static void For2D(int top, int bottom, int left, int right, in TAction action, int minimumActionsPerThread) { }

	public static void For2D(int top, int bottom, int left, int right, in TAction action) { }

	public static void For2D(int top, int bottom, int left, int right, int minimumActionsPerThread) { }

	public static void For2D(int top, int bottom, int left, int right) { }

	public static void For2D(Rectangle area, in TAction action, int minimumActionsPerThread) { }

	public static void For2D(Rectangle area, in TAction action) { }

	public static void For2D(Rectangle area, int minimumActionsPerThread) { }

	public static void For2D(Rectangle area) { }

	public static void For2D(Range i, Range j, in TAction action, int minimumActionsPerThread) { }

	public static void For2D(Range i, Range j, in TAction action) { }

	public static void For2D(Range i, Range j, int minimumActionsPerThread) { }

	public static void For2D(Range i, Range j) { }

	public static void ForEach(Memory2D<TItem> memory, in TAction action, int minimumActionsPerThread) { }

	public static void ForEach(Memory2D<TItem> memory, in TAction action) { }

	public static void ForEach(Memory2D<TItem> memory, int minimumActionsPerThread) { }

	public static void ForEach(Memory2D<TItem> memory) { }

	public static void ForEach(Memory<TItem> memory, in TAction action, int minimumActionsPerThread) { }

	public static void ForEach(Memory<TItem> memory, in TAction action) { }

	public static void ForEach(Memory<TItem> memory, int minimumActionsPerThread) { }

	public static void ForEach(Memory<TItem> memory) { }

	public static void ForEach(ReadOnlyMemory<TItem> memory) { }

	public static void ForEach(ReadOnlyMemory2D<TItem> memory, in TAction action) { }

	public static void ForEach(ReadOnlyMemory2D<TItem> memory, int minimumActionsPerThread) { }

	public static void ForEach(ReadOnlyMemory2D<TItem> memory) { }

	public static void ForEach(ReadOnlyMemory<TItem> memory, in TAction action, int minimumActionsPerThread) { }

	public static void ForEach(ReadOnlyMemory<TItem> memory, in TAction action) { }

	public static void ForEach(ReadOnlyMemory<TItem> memory, int minimumActionsPerThread) { }

	public static void ForEach(ReadOnlyMemory2D<TItem> memory, in TAction action, int minimumActionsPerThread) { }

	[NullableContext(1)]
	private static void ThrowArgumentExceptionForRangeIndexFromEnd(string name) { }

	private static void ThrowArgumentOutOfRangeExceptionForInvalidMinimumActionsPerThread() { }

	private static void ThrowArgumentOutOfRangeExceptionForLeftGreaterThanRight() { }

	private static void ThrowArgumentOutOfRangeExceptionForStartGreaterThanEnd() { }

	private static void ThrowArgumentOutOfRangeExceptionForTopGreaterThanBottom() { }

}

