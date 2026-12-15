namespace System.Threading.Tasks;

internal class ParallelLoopStateFlags32 : ParallelLoopStateFlags
{
	internal int _lowestBreakIteration; //Field offset: 0x18

	internal int LowestBreakIteration
	{
		internal get { } //Length: 22
	}

	public ParallelLoopStateFlags32() { }

	internal int get_LowestBreakIteration() { }

	internal bool ShouldExitLoop(int CallerIteration) { }

	internal bool ShouldExitLoop() { }

}

