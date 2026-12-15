namespace Tripolygon.UModelerX.Runtime;

public class EdMeshBackup : PartialEdMesh, ISerializationCallbackReceiver
{
	protected EdMeshIDSet backupCacheIDSet; //Field offset: 0x100
	[CompilerGenerated]
	private bool <BackupCacheChecker>k__BackingField; //Field offset: 0x108
	protected Dictionary<Int32, Int32> BackupVertexIndex; //Field offset: 0x110
	protected Dictionary<Int32, Int32> BackupEdgeIndex; //Field offset: 0x118
	protected Dictionary<Int32, Int32> BackupLoopIndex; //Field offset: 0x120
	protected Dictionary<Int32, Int32> BackupFaceIndex; //Field offset: 0x128
	protected Dictionary<Int32, Int32> BackupFaceHoleIndex; //Field offset: 0x130
	protected Dictionary<Int32, Int32> BackupUVIndex; //Field offset: 0x138
	protected Dictionary<Int32, Int32> BackupFaceUVParamIndex; //Field offset: 0x140
	protected Dictionary<Int32, Int32> BackupFaceColorIndex; //Field offset: 0x148
	protected Dictionary<Int32, Int32> BackupFaceHotspotIndex; //Field offset: 0x150
	protected Dictionary<Int32, Int32> BackupFaceTriangulationHintIndex; //Field offset: 0x158
	protected Dictionary<Int32, Int32> BackupLoopCustomNormalIndex; //Field offset: 0x160
	protected Dictionary<Int32, Int32> BackupEdgeFlagIndex; //Field offset: 0x168

	public bool BackupCacheChecker
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public EdMeshIDSet BackupCacheIDSet
	{
		 get { } //Length: 8
	}

	public EdMeshBackup() { }

	public virtual void AddEdge(int edgeID, EdMesh edMesh) { }

	public virtual void AddFace(int faceID, EdMesh edMesh) { }

	public virtual void AddFaceHole(int holeID, EdMesh edMesh) { }

	public virtual void AddLoop(int loopID, EdMesh edMesh) { }

	public virtual void AddUV(int uvID, EdMesh edMesh) { }

	public virtual void AddVertex(int vertexID, EdMesh edMesh) { }

	public void BackupEdge(int edgeID, EdMesh edMesh) { }

	public void BackupEdges(IEnumerable<Int32> edgeIDs, EdMesh edMesh) { }

	public void BackupFace(int inFaceID, EdMesh edMesh) { }

	public void BackupFaceHole(int inFaceHoleID, EdMesh edMesh) { }

	public void BackupFaceHoles(IEnumerable<Int32> inFaceHoleIDs, EdMesh edMesh) { }

	public void BackupFaces(IEnumerable<Int32> inFaceIDs, EdMesh edMesh) { }

	public void BackupLoop(int loopID, EdMesh edMesh) { }

	public void BackupLoops(IEnumerable<Int32> loopIDs, EdMesh edMesh) { }

	public void BackupUV(int inUVID, EdMesh edMesh) { }

	public void BackupUVs(IEnumerable<Int32> inUVIDs, EdMesh edMesh) { }

	public void BackupVertex(int vertexID, EdMesh edMesh) { }

	public void BackupVertexModified(int vertexID, EdMesh edMesh) { }

	public void BackupVertices(IEnumerable<Int32> vertexIDs, EdMesh edMesh) { }

	public virtual void Clear() { }

	public override void FlushBackupCache(EdMesh edMesh) { }

	[CompilerGenerated]
	public bool get_BackupCacheChecker() { }

	public EdMeshIDSet get_BackupCacheIDSet() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void SaveEdge(int edgeID, EdMesh edMesh) { }

	public void SaveFace(int inFaceID, EdMesh edMesh) { }

	public void SaveFaceHole(int inFaceHoleID, EdMesh edMesh) { }

	public void SaveLoop(int inLoopID, EdMesh edMesh) { }

	public void SaveUV(int inUVID, EdMesh edMesh) { }

	public void SaveVertex(int vertexID, EdMesh edMesh) { }

	public void SaveVertexPreCheck(int vertexID, EdMesh edMesh) { }

	[CompilerGenerated]
	public void set_BackupCacheChecker(bool value) { }

	public int TryGetEdgeIndex(int edgeID) { }

	public int TryGetFaceColorIndex(int faceID) { }

	public int TryGetFaceIndex(int faceID) { }

	public int TryGetFaceTriangulationHintIndex(int faceID) { }

	public int TryGetFaceUVParamIndex(int faceID) { }

	public int TryGetLoopIndex(int loopID) { }

	public int TryGetUVIndex(int uvID) { }

	public int TryGetVertexIndex(int vertexID) { }

	protected override void UpdateIDSet() { }

}

