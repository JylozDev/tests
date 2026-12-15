namespace Tripolygon.UModelerX.Runtime;

public abstract class UMXTracker : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected readonly EdMesh edMesh; //Field offset: 0x10
	protected readonly int initElemID; //Field offset: 0x18
	[CompilerGenerated]
	private int <Current>k__BackingField; //Field offset: 0x1C
	protected HashSet<Int32> loopCheck; //Field offset: 0x20

	public override int Current
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected override int LoopCheckCurrent
	{
		 get { } //Length: 4
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 33
	}

	protected UMXTracker(EdMesh inEdMesh, int inInitElemID) { }

	[CompilerGenerated]
	public override int get_Current() { }

	protected override int get_LoopCheckCurrent() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	[CompilerGenerated]
	protected void set_Current(int value) { }

	protected abstract bool StepNext() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

