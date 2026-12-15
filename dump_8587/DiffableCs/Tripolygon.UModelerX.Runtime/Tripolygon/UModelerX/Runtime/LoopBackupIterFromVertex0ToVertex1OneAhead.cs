namespace Tripolygon.UModelerX.Runtime;

public class LoopBackupIterFromVertex0ToVertex1OneAhead : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	private readonly int faceID; //Field offset: 0x10
	private readonly int startVertexID; //Field offset: 0x14
	private readonly int endVertexID; //Field offset: 0x18
	private readonly EdMeshPartialBackup edMesh; //Field offset: 0x20
	private int currentLoopID; //Field offset: 0x28

	public override int Current
	{
		 get { } //Length: 4
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 33
	}

	public LoopBackupIterFromVertex0ToVertex1OneAhead(EdMeshPartialBackup inEdMesh, int inFaceID, int inVertexID0, int inVertexID1) { }

	public override int get_Current() { }

	protected int GetCurrentElem() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

