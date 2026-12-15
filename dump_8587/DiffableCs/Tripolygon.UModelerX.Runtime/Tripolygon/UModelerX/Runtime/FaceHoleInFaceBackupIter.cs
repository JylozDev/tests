namespace Tripolygon.UModelerX.Runtime;

public class FaceHoleInFaceBackupIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected EdMeshPartialBackup edMesh; //Field offset: 0x10
	protected int faceID; //Field offset: 0x18
	protected int currentHoleID; //Field offset: 0x1C

	public override int Current
	{
		 get { } //Length: 4
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 33
	}

	public FaceHoleInFaceBackupIter(EdMeshPartialBackup inEdMesh, int inFaceID) { }

	public override int get_Current() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

