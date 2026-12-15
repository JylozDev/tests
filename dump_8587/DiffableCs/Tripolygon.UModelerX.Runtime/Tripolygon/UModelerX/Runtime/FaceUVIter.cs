namespace Tripolygon.UModelerX.Runtime;

public class FaceUVIter : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
{
	protected readonly int UVChannel; //Field offset: 0x10
	private FaceToLoopWalker walker; //Field offset: 0x18
	private int CurrentUV; //Field offset: 0x20

	public override int Current
	{
		 get { } //Length: 4
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 33
	}

	public FaceUVIter(EdMesh inEdMesh, int inFaceID, int uvChannel, bool inReverseIter = false) { }

	public override int get_Current() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

