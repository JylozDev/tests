namespace Tripolygon.UModelerX.Runtime;

public struct EdFaceHoleHelper
{
	private readonly EdMesh edMesh; //Field offset: 0x0
	private readonly int holeID; //Field offset: 0x8

	public bool IsAlive
	{
		 get { } //Length: 81
	}

	public EdFaceHoleHelper(EdMesh inEdMesh, int inHoleID) { }

	public bool get_IsAlive() { }

	public EdMesh GetEdMesh() { }

	public int GetEntryLoopID() { }

	public EdFaceHole GetFaceHole() { }

	public int GetFaceID() { }

	public int GetID() { }

	public Int32[] GetLoopList() { }

	public int GetNextHoleID() { }

	public int GetPrevHoleID() { }

	public void GetUVList(int uvChannel, List<Int32> faceHoleUVIDs) { }

	public void GetVertexList(List<Int32> faceHoleVertexIDs) { }

	public void SetEntryLoopID(int entryLoopID) { }

	public void SetFaceID(int faceID) { }

	public void SetNextHoleID(int holeID) { }

	public void SetPrevHoleID(int holeID) { }

	public virtual string ToString() { }

}

