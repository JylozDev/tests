namespace System.Threading.Tasks;

public static class Parallel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public OperationCanceledException oce; //Field offset: 0x0
		public ParallelOptions parallelOptions; //Field offset: 0x0
		public ParallelLoopStateFlags32 sharedPStateFlags; //Field offset: 0x0
		public RangeManager rangeManager; //Field offset: 0x0
		public int forkJoinContextID; //Field offset: 0x0
		public Action<Int32, ParallelLoopState> bodyWithState; //Field offset: 0x0
		public Func<Int32, ParallelLoopState, TLocal, TLocal> bodyWithLocal; //Field offset: 0x0
		public Func<TLocal> localInit; //Field offset: 0x0
		public Action<Int32> body; //Field offset: 0x0
		public Action<TLocal> localFinally; //Field offset: 0x0

		public <>c__DisplayClass19_0`1() { }

		internal void <ForWorker>b__0(object o) { }

		internal void <ForWorker>b__1(ref RangeWorker currentWorker, int timeout, out bool replicationDelegateYieldedBeforeCompletion) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public OperationCanceledException oce; //Field offset: 0x0
		public ParallelOptions parallelOptions; //Field offset: 0x0
		public ParallelLoopStateFlags64 sharedPStateFlags; //Field offset: 0x0
		public int forkJoinContextID; //Field offset: 0x0
		public Action<TSource, ParallelLoopState> bodyWithState; //Field offset: 0x0
		public Action<TSource, ParallelLoopState, Int64> bodyWithStateAndIndex; //Field offset: 0x0
		public Func<TSource, ParallelLoopState, TLocal, TLocal> bodyWithStateAndLocal; //Field offset: 0x0
		public Func<TSource, ParallelLoopState, Int64, TLocal, TLocal> bodyWithEverything; //Field offset: 0x0
		public Func<TLocal> localInit; //Field offset: 0x0
		public OrderablePartitioner<TSource> orderedSource; //Field offset: 0x0
		public IEnumerable<KeyValuePair`2<Int64, TSource>> orderablePartitionerSource; //Field offset: 0x0
		public Action<TSource> simpleBody; //Field offset: 0x0
		public IEnumerable<TSource> partitionerSource; //Field offset: 0x0
		public Action<TLocal> localFinally; //Field offset: 0x0

		public <>c__DisplayClass44_0`2() { }

		internal void <PartitionerForEachWorker>b__0(object o) { }

		internal void <PartitionerForEachWorker>b__1(ref IEnumerator partitionState, int timeout, out bool replicationDelegateYieldedBeforeCompletion) { }

	}

	internal static int s_forkJoinContextID; //Field offset: 0x0
	internal static readonly ParallelOptions s_defaultParallelOptions; //Field offset: 0x8

	private static Parallel() { }

	private static bool CheckTimeoutReached(int timeoutOccursAt) { }

	private static int ComputeTimeoutPoint(int timeoutLength) { }

	public static ParallelLoopResult For(int fromInclusive, int toExclusive, ParallelOptions parallelOptions, Action<Int32> body) { }

	public static ParallelLoopResult ForEach(Partitioner<TSource> source, Action<TSource, ParallelLoopState> body) { }

	private static ParallelLoopResult ForWorker(int fromInclusive, int toExclusive, ParallelOptions parallelOptions, Action<Int32> body, Action<Int32, ParallelLoopState> bodyWithState, Func<Int32, ParallelLoopState, TLocal, TLocal> bodyWithLocal, Func<TLocal> localInit, Action<TLocal> localFinally) { }

	private static ParallelLoopResult PartitionerForEachWorker(Partitioner<TSource> source, ParallelOptions parallelOptions, Action<TSource> simpleBody, Action<TSource, ParallelLoopState> bodyWithState, Action<TSource, ParallelLoopState, Int64> bodyWithStateAndIndex, Func<TSource, ParallelLoopState, TLocal, TLocal> bodyWithStateAndLocal, Func<TSource, ParallelLoopState, Int64, TLocal, TLocal> bodyWithEverything, Func<TLocal> localInit, Action<TLocal> localFinally) { }

	private static OperationCanceledException ReduceToSingleCancellationException(ICollection exceptions, CancellationToken cancelToken) { }

	private static void ThrowSingleCancellationExceptionOrOtherException(ICollection exceptions, CancellationToken cancelToken, Exception otherException) { }

}

