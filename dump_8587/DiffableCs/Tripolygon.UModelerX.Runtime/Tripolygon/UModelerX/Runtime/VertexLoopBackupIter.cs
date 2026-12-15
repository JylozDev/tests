namespace Tripolygon.UModelerX.Runtime;

public class VertexLoopBackupIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected readonly EdMeshPartialBackup edMesh; //Field offset: 0x10
	protected readonly int vertexID; //Field offset: 0x18
	protected int loopID; //Field offset: 0x1C
	protected int currentEdgeID; //Field offset: 0x20
	protected int currentLoopID; //Field offset: 0x24

	public override int Current
	{
		 get { } //Length: 4
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 33
	}

	public VertexLoopBackupIter(EdMeshPartialBackup inEdMesh, int inVertexID) { }

	private bool EdgeNext() { }

	public override int get_Current() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	private bool LoopNext() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

