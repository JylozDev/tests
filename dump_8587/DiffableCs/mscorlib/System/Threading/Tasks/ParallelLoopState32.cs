namespace System.Threading.Tasks;

internal class ParallelLoopState32 : ParallelLoopState
{
	private readonly ParallelLoopStateFlags32 _sharedParallelStateFlags; //Field offset: 0x18
	private int _currentIteration; //Field offset: 0x20

	internal int CurrentIteration
	{
		internal set { } //Length: 4
	}

	internal ParallelLoopState32(ParallelLoopStateFlags32 sharedParallelStateFlags) { }

	internal void set_CurrentIteration(int value) { }

}

