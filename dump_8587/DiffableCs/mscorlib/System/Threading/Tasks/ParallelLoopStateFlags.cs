namespace System.Threading.Tasks;

internal class ParallelLoopStateFlags
{
	private int _loopStateFlags; //Field offset: 0x10

	internal int LoopStateFlags
	{
		internal get { } //Length: 22
	}

	public ParallelLoopStateFlags() { }

	internal bool AtomicLoopStateUpdate(int newState, int illegalStates) { }

	internal bool AtomicLoopStateUpdate(int newState, int illegalStates, ref int oldState) { }

	internal bool Cancel() { }

	internal int get_LoopStateFlags() { }

	internal void SetExceptional() { }

}

