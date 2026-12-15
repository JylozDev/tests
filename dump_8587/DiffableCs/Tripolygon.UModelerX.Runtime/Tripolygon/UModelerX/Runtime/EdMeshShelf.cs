namespace Tripolygon.UModelerX.Runtime;

public class EdMeshShelf : ScriptableObject
{
	private enum LineFlow : int
	{
		Convex = 0,
		Strait = 1,
		Reverse = 2,
		Stop = 3,
	}

	internal enum ShelfStage : int
	{
		Initailize = 0,
		Backup = 1,
		KillElement = 2,
		CreateElement = 3,
		ModifyElement = 4,
		Done = 5,
	}

	private static HashSet<Int32> vertexChecker; //Field offset: 0x0
	private static HashSet<Int32> uvChecker; //Field offset: 0x8
	public EdMeshBackup backup; //Field offset: 0x18
	public EdMeshIDSet KillIDSet; //Field offset: 0x20
	public EdMeshIDSet CreateIDSet; //Field offset: 0x28
	public EdMeshModified modified; //Field offset: 0x30
	public EdMesh edMesh; //Field offset: 0x38
	[SerializeField]
	private ShelfStage stageClear; //Field offset: 0x40
	[SerializeField]
	private IEdMeshShelfExecutor edMeshShelfExecutor; //Field offset: 0x48

	private static EdMeshShelf() { }

	public EdMeshShelf() { }

	public void BackupEdge(int edgeID) { }

	public void BackupEdges(IEnumerable<Int32> edgeIDs) { }

	public void BackupFace(int inFaceID) { }

	public void BackupFaceHole(int inFaceHoleID) { }

	public void BackupFaceHoles(IEnumerable<Int32> inFaceHoleIDs) { }

	public void BackupFaces(IEnumerable<Int32> inFaceIDs) { }

	public void BackupLoop(int loopID) { }

	public void BackupUV(int inUVID) { }

	public void BackupUVs(IEnumerable<Int32> inUVIDs) { }

	public void BackupVertex(int vertexID) { }

	public void BackupVertexModified(int vertexID) { }

	public void BackupVertices(IEnumerable<Int32> vertexIDs) { }

	public static bool CheckFaceMultiUV(ref List<Int32>& vertexIDs, ref List<ValueTuple`2<Int32, List`1<Int32>>>& uvChannelList) { }

	public static bool CheckFaces(ref List<Int32>& vertexIDs) { }

	public static bool CheckFaces(ref List<Int32>& vertexIDs, ref List<Int32>& uvIDs) { }

	public static bool CheckOnlyFaceMultiUV(ref List<Int32>& vertexIDs, ref List<ValueTuple`2<Int32, List`1<Int32>>>& uvChannelList) { }

	public void Clear() { }

	public static List<Int32> ClearNoArea(List<Vector3> vertexPoses, List<Int32> vertexIDs) { }

	public static List<List`1<Int32>> ClearNoAreas(List<List`1<Vector3>> vertexPoses, List<List`1<Int32>> facesVertexIDs) { }

	public int CreateEdge(int inVertexID0, int inVertexID1, int reservedEdgeID = -1) { }

	public Int32[] CreateEdges(IEnumerable<Int32> inVertexIDs) { }

	public int CreateFace(IEnumerable<Int32> inVertexIDs, IEnumerable<Int32> inUVIDs = null, int inReservedFaceID = -1, IEnumerable<Int32> inReservedEdgeIDs = null, bool hintPlane = false, PlaneEx inHintPlane = null) { }

	public int CreateFace1(IEnumerable<Int32> inVertexIDs) { }

	public int CreateFaceMultiUV(IEnumerable<Int32> inVertexIDs, Dictionary<Int32, List`1<Int32>> inMultiUVIDs, int inReservedFaceID = -1) { }

	public int CreateFaceMultiUV(IEnumerable<Int32> inVertexIDs, List<ValueTuple`2<Int32, List`1<Int32>>> inMultiUVIDs, int inReservedFaceID = -1) { }

	public Int32[] CreateFaces(List<List`1<Int32>> inVertexIDses, List<List`1<Int32>> inUVIDses) { }

	public Int32[] CreateFaces(IEnumerable<IEnumerable`1<Int32>> inVertexIDses) { }

	public Int32[] CreateFacesMultiUV(List<List`1<Int32>> inVertexIDses, List<List`1<ValueTuple`2<Int32, List`1<Int32>>>> inMultiUVIDses) { }

	public int CreateHoleInFace(int inFaceID, IEnumerable<Int32> inVertexIDs, IEnumerable<Int32> inUVIDs, int reservedFaceHoleID = -1) { }

	public int CreateHoleInFaceMultiUV(int inFaceID, IEnumerable<Int32> inVertexIDs, List<ValueTuple`2<Int32, List`1<Int32>>> inMultiUVIDs) { }

	public int CreateUV(Vector2 inUVPos) { }

	public int CreateUV(Vector2 inUVPos, int inVertexID) { }

	public Int32[] CreateUVs(IEnumerable<Vector2> inUVIDs) { }

	public Int32[] CreateUVs(IEnumerable<Vector2> inUVIDs, IEnumerable<Int32> inVertexIDs) { }

	public Int32[] CreateUVs(int inUVCount) { }

	public int CreateVertex(Vector3 inVertexPos) { }

	public Int32[] CreateVertices(int inVerticeCount) { }

	public Int32[] CreateVertices(IEnumerable<Vector3> inVertexPoses) { }

	public void Execute() { }

	public int FindBackupEdgeID(int vertexID0, int vertexID1) { }

	public void FlushBackupCache() { }

	public void FlushModifierCache() { }

	public BoneWeight GetBackupBoneWeight(int vertexID) { }

	public EdEdge GetBackupEdge(int edgeID) { }

	public EdFace GetBackupFace(int faceID) { }

	public EdLoop GetBackupLoop(int loopID) { }

	public int GetBackupLoopMultiUV(int loopID, int uvChannel) { }

	public Vector2 GetBackupUVPos(int uvID) { }

	public EdVertex GetBackupVertex(int vertexID) { }

	public Vector3 GetBackupVertexPos(int vertexID) { }

	public EdMesh GetEdMesh() { }

	public ShelfStage GetShelfStageClear() { }

	public void HintUpdate(bool isCreateUpdate) { }

	private void HintUpdate(EdMeshIDSet meshIDSet, EdBuildHint edBuildHint) { }

	public void InheritFace(int backupFaceID, int newFaceID) { }

	public void InitailizeShelfStageClear(ShelfStage inShelfStage) { }

	public void KillEdge(int inEdgeID) { }

	public void KillEdges(IEnumerable<Int32> inEdgeIDs) { }

	public void KillFace(int inFaceID) { }

	public void KillFaces(IEnumerable<Int32> inFaceIDs) { }

	public void KillHoleInFace(int inFaceHoleID) { }

	public void KillHolesInFace(IEnumerable<Int32> inFaceHoleIDs) { }

	public void KillLoop(int loopID) { }

	public void KillOnlyEdge(int inEdgeID) { }

	public void KillOnlyEdges(IEnumerable<Int32> inEdgeIDs) { }

	public void KillOnlyFace(int inFaceID) { }

	public void KillOnlyFaceHoles(IEnumerable<Int32> inFaceHoleIDs) { }

	public void KillOnlyFaces(IEnumerable<Int32> inFaceIDs) { }

	public void KillOnlyHoleInFace(int inFaceHoleID) { }

	public void KillOnlyLoop(int loopID) { }

	public void KillUV(int inUVID) { }

	public void KillUVs(IEnumerable<Int32> inUVIDs) { }

	public void KillVertex(int inVertexID) { }

	public void KillVertices(IEnumerable<Int32> inVertexIDs) { }

	public void RecordEdge(int inEdgeID) { }

	public void RecordEdges(IEnumerable<Int32> inEdgeIDs) { }

	public void RecordFace(int inFaceID) { }

	public void RecordFaces(IEnumerable<Int32> inFaceIDs) { }

	public void RecordHoleInFace(int inFaceHoleID) { }

	public void RecordHolesInFace(IEnumerable<Int32> inFaceHoleIDs) { }

	public void RecordLoop(int inLoopID) { }

	public void RecordLoops(IEnumerable<Int32> inLoopIDs) { }

	public void RecordUV(int inUVID) { }

	public void RecordUVs(IEnumerable<Int32> inUVIDs) { }

	public void RecordVertex(int inVertexID) { }

	public void RecordVertices(IEnumerable<Int32> inVertexIDs) { }

	public void Redo() { }

	public static List<Int32> RemoveDuplicate(List<Int32> elemIDs) { }

	public void SetEdMesh(EdMesh inEdMesh) { }

	public void SetExecutor(IEdMeshShelfExecutor inShelfExecutor) { }

	public void SetLoopUVID(int uvChannel, int inLoopID, int inUVID) { }

	public void SetLoopUVIDs(int uvChannel, List<Int32> inLoopIDs, List<Int32> inUVIDs) { }

	public void SetShelfStageClear(ShelfStage inShelfStage) { }

	public static List<List`1<Int32>> SplitFaces(List<Int32> vertexIDs) { }

	public void StageClear() { }

	public void Undo() { }

	public void UpdateFaceUnwrap(int uvChannel, IEnumerable<Int32> inFaceIDs) { }

	public void UpdateModified(EdBuildHint hint) { }

	public void UpdateRecord() { }

}

