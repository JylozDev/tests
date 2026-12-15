namespace Tripolygon.UModelerX.Runtime;

public class DiskEdgeIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected int currentEdgeID; //Field offset: 0x10
	private VertexToEdgeWalker walker; //Field offset: 0x18

	public override int Current
	{
		 get { } //Length: 95
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 33
	}

	public DiskEdgeIter(EdMesh inEdMesh, int inVertexID) { }

	public override int get_Current() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

