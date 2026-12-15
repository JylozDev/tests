namespace System.Threading.Tasks;

internal class ParallelLoopStateFlags64 : ParallelLoopStateFlags
{
	internal long _lowestBreakIteration; //Field offset: 0x18

	internal long LowestBreakIteration
	{
		internal get { } //Length: 44
	}

	public ParallelLoopStateFlags64() { }

	internal long get_LowestBreakIteration() { }

	internal bool ShouldExitLoop(long CallerIteration) { }

}

