namespace Tripolygon.UModelerX.Runtime;

public class RadialFaceBackupIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected readonly EdMeshPartialBackup edMesh; //Field offset: 0x10
	protected readonly int edgeID; //Field offset: 0x18
	protected int currentLoopID; //Field offset: 0x1C

	public override int Current
	{
		 get { } //Length: 40
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 61
	}

	public RadialFaceBackupIter(EdMeshPartialBackup inEdMesh, int inEdgeID) { }

	public override int get_Current() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public static void GetRadialFaces(EdMeshPartialBackup edMesh, int edgeID, List<Int32> edgeRadialFaces) { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

