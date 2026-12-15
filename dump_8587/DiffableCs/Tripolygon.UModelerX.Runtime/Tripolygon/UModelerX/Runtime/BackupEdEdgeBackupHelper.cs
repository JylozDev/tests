namespace Tripolygon.UModelerX.Runtime;

public struct BackupEdEdgeBackupHelper
{
	public EdMeshShelf edMeshShelf; //Field offset: 0x0
	public EdMesh edMesh; //Field offset: 0x8
	public EdMeshBackup edMeshShelfBackup; //Field offset: 0x10
	public int edgeID; //Field offset: 0x18
	public EdEdge edge; //Field offset: 0x1C

	public int LoopID
	{
		 get { } //Length: 4
	}

	public int V0DLNextEdgeID
	{
		 get { } //Length: 4
	}

	public int V0DLPrevEdgeID
	{
		 get { } //Length: 4
	}

	public int V0ID
	{
		 get { } //Length: 4
	}

	public Vector3 V0Pos
	{
		 get { } //Length: 65
	}

	public int V1DLNextEdgeID
	{
		 get { } //Length: 4
	}

	public int V1DLPrevEdgeID
	{
		 get { } //Length: 4
	}

	public int V1ID
	{
		 get { } //Length: 4
	}

	public Vector3 V1Pos
	{
		 get { } //Length: 65
	}

	public BackupEdEdgeBackupHelper(EdMeshShelf inEdMeshShelf, int inEdgeID) { }

	public int get_LoopID() { }

	public int get_V0DLNextEdgeID() { }

	public int get_V0DLPrevEdgeID() { }

	public int get_V0ID() { }

	public Vector3 get_V0Pos() { }

	public int get_V1DLNextEdgeID() { }

	public int get_V1DLPrevEdgeID() { }

	public int get_V1ID() { }

	public Vector3 get_V1Pos() { }

	public Vector3 GetAnotherVertexPosition(int vID) { }

	public int GetAnotherVID(int vID) { }

	public EdEdge GetEdge() { }

	public EdMeshBackup GetEdMeshBackup() { }

	public int GetID() { }

	public int GetRadialFirstLoopIDByVertexID(int vertexID) { }

	public bool IsBorder() { }

	public bool IsSingle() { }

}

