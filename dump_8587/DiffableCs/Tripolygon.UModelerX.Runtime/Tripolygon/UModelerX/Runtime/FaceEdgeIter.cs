namespace Tripolygon.UModelerX.Runtime;

public class FaceEdgeIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected readonly int faceID; //Field offset: 0x10
	protected readonly EdMesh edMesh; //Field offset: 0x18
	protected int currentLoopID; //Field offset: 0x20
	private FaceToLoopWalker walker; //Field offset: 0x28

	public override int Current
	{
		 get { } //Length: 45
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 67
	}

	public FaceEdgeIter(EdMesh inEdMesh, int inFaceID) { }

	public override int get_Current() { }

	protected int GetCurrentElem() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

