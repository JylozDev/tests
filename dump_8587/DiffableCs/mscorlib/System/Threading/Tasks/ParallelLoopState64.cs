namespace System.Threading.Tasks;

internal class ParallelLoopState64 : ParallelLoopState
{
	private readonly ParallelLoopStateFlags64 _sharedParallelStateFlags; //Field offset: 0x18
	private long _currentIteration; //Field offset: 0x20

	internal long CurrentIteration
	{
		internal set { } //Length: 5
	}

	internal ParallelLoopState64(ParallelLoopStateFlags64 sharedParallelStateFlags) { }

	internal void set_CurrentIteration(long value) { }

}

