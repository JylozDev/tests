namespace Tripolygon.UModelerX.Runtime;

public abstract class FaceHoleElemIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected readonly EdMesh edMesh; //Field offset: 0x10
	protected int currentLoopID; //Field offset: 0x18
	private FaceHoleToLoopWalker walker; //Field offset: 0x20

	public override int Current
	{
		 get { } //Length: 20
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 49
	}

	protected FaceHoleElemIter(EdMesh inEdMesh, int inFaceHoleID) { }

	public override int get_Current() { }

	protected abstract int GetCurrentElem() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

