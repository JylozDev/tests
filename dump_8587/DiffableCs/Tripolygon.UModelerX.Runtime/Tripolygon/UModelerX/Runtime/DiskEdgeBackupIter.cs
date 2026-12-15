namespace Tripolygon.UModelerX.Runtime;

public class DiskEdgeBackupIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected readonly EdMeshPartialBackup edMesh; //Field offset: 0x10
	protected readonly int vertexID; //Field offset: 0x18
	protected int currentEdgeID; //Field offset: 0x1C

	public override int Current
	{
		 get { } //Length: 4
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 33
	}

	public DiskEdgeBackupIter(EdMeshPartialBackup inEdMesh, int inVertexID) { }

	public override int get_Current() { }

	public static void GetDiskEdges(EdMeshPartialBackup inEdMesh, int inVertexID, List<Int32> edgeIDs) { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

