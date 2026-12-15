namespace Tripolygon.UModelerX.Runtime;

public class FaceToFaceHoleWalker
{
	protected EdMesh edMesh; //Field offset: 0x10
	protected int faceID; //Field offset: 0x18
	protected int holeID; //Field offset: 0x1C
	protected int CurrentHole; //Field offset: 0x20
	private HashSet<Int32> checkHoleHash; //Field offset: 0x28

	public int Current
	{
		 get { } //Length: 4
	}

	public FaceToFaceHoleWalker(EdMesh inEdMesh) { }

	private bool CheckNext() { }

	private string CurrentErrorData() { }

	public int get_Current() { }

	public bool MoveNextGetHole(out int currentHole) { }

	private void Reset() { }

	public void SetFaceID(int inFaceID) { }

	private bool StepNext() { }

}

