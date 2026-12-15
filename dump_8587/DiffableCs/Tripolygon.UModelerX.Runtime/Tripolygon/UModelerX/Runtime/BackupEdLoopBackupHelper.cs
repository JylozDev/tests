namespace Tripolygon.UModelerX.Runtime;

public struct BackupEdLoopBackupHelper
{
	public EdMeshShelf edMeshShelf; //Field offset: 0x0
	public EdMesh edMesh; //Field offset: 0x8
	public EdMeshBackup edMeshShelfBackup; //Field offset: 0x10
	public int loopID; //Field offset: 0x18
	public EdLoop loop; //Field offset: 0x1C

	public int EdgeID
	{
		 get { } //Length: 4
	}

	public int FaceHoleID
	{
		 get { } //Length: 4
	}

	public int FaceID
	{
		 get { } //Length: 4
	}

	public int LoopNextID
	{
		 get { } //Length: 4
	}

	public int LoopPrevID
	{
		 get { } //Length: 4
	}

	public int RadialNextID
	{
		 get { } //Length: 4
	}

	public int RadialPrevID
	{
		 get { } //Length: 4
	}

	public int VertexID
	{
		 get { } //Length: 4
	}

	public Vector3 VertexPos
	{
		 get { } //Length: 65
	}

	public BackupEdLoopBackupHelper(EdMeshShelf inEdMeshShelf, int inLoopID) { }

	public int get_EdgeID() { }

	public int get_FaceHoleID() { }

	public int get_FaceID() { }

	public int get_LoopNextID() { }

	public int get_LoopPrevID() { }

	public int get_RadialNextID() { }

	public int get_RadialPrevID() { }

	public int get_VertexID() { }

	public Vector3 get_VertexPos() { }

	public EdMeshBackup GetEdMeshBackup() { }

	public int GetID() { }

	public Vector2 GetNextLoopUV(int uvChannel) { }

	public int GetNextLoopUVID(int uvChannel) { }

	public int GetNextLoopVertexID() { }

	public Vector3 GetNextLoopVertexPos() { }

	public Vector2 GetPrevLoopUV(int uvChannel) { }

	public int GetPrevLoopUVID(int uvChannel) { }

	public int GetPrevLoopVertexID() { }

	public Vector3 GetPrevLoopVertexPos() { }

	internal byte GetUnwrappedChannel() { }

	public Vector2 GetUV(int uvChannel) { }

	public int GetUVID(int uvChannel) { }

	public void SetLoopID(int inLoopID) { }

	public virtual string ToString() { }

}

