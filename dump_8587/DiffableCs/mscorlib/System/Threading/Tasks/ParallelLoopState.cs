namespace System.Threading.Tasks;

[DebuggerDisplay("ShouldExitCurrentIteration = {ShouldExitCurrentIteration}")]
public class ParallelLoopState
{
	private readonly ParallelLoopStateFlags _flagsBase; //Field offset: 0x10

	internal ParallelLoopState(ParallelLoopStateFlags fbase) { }

}

