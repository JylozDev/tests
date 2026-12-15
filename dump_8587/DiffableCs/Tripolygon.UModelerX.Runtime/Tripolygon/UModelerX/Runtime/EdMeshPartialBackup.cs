namespace Tripolygon.UModelerX.Runtime;

public class EdMeshPartialBackup : ISerializationCallbackReceiver
{
	[SerializeField]
	public EdMesh edMesh; //Field offset: 0x10
	[SerializeField]
	public EdMeshPartialBackupPool<EdVertex> VertexPartialPool; //Field offset: 0x18
	[SerializeField]
	public EdMeshPartialBackupPool<EdEdge> EdgePartialPool; //Field offset: 0x20
	[SerializeField]
	public EdMeshPartialBackupPool<EdLoop> LoopPartialPool; //Field offset: 0x28
	[SerializeField]
	public EdMeshPartialBackupPool<EdFace> FacePartialPool; //Field offset: 0x30
	[SerializeField]
	public EdMeshPartialBackupPool<EdFaceHole> FaceHolePartialPool; //Field offset: 0x38
	[SerializeField]
	public EdMeshPartialBackupPool<EdUV> UVPartialPool; //Field offset: 0x40
	[SerializeField]
	public List<Vector3> Positions; //Field offset: 0x48
	[SerializeField]
	public List<BoneWeight> BoneWeights; //Field offset: 0x50
	[SerializeField]
	public List<Color> Colors; //Field offset: 0x58
	public List<Vector2> UVCoords; //Field offset: 0x60
	[SerializeField]
	public List<PlaneEx> FacePlanes; //Field offset: 0x68
	[SerializeField]
	public List<AABB> FaceBoundBox; //Field offset: 0x70
	[SerializeField]
	public List<Int32> FaceVertexNum; //Field offset: 0x78
	[SerializeReference]
	public List<IExtraPoolBackup> ExtraPartialPool; //Field offset: 0x80
	public Dictionary<EdElemPool, IExtraPoolBackup> ExtraPartialPoolDictionary; //Field offset: 0x88
	public int VertexSize; //Field offset: 0x90
	public int EdgeSize; //Field offset: 0x94
	public int LoopSize; //Field offset: 0x98
	public int FaceSize; //Field offset: 0x9C
	public int FaceHoleSize; //Field offset: 0xA0
	public int UVSize; //Field offset: 0xA4

	public EdMeshPartialBackup(EdMesh edMesh) { }

	public override void AddEdge(int edgeID, EdMesh edMesh) { }

	public override void AddFace(int faceID, EdMesh edMesh) { }

	public override void AddFaceHole(int faceHoleID, EdMesh edMesh) { }

	public override void AddLoop(int loopID, EdMesh edMesh) { }

	public override void AddUV(int uvID, EdMesh edMesh) { }

	public override void AddVertex(int vertexID, EdMesh edMesh) { }

	public void Backup() { }

	public void Clear() { }

	internal int EdgeGetLoopID(int edgeID) { }

	internal int EdgeGetV0DLNextEdgeID(int edgeID) { }

	internal int EdgeGetV0DLPrevEdgeID(int edgeID) { }

	internal int EdgeGetV0ID(int edgeID) { }

	internal int EdgeGetV1DLNextEdgeID(int edgeID) { }

	internal int EdgeGetV1DLPrevEdgeID(int edgeID) { }

	internal int EdgeGetV1ID(int edgeID) { }

	internal AABB FaceGetBoundBox(int faceID) { }

	internal int FaceGetEntryHoleID(int faceID) { }

	internal int FaceGetEntryLoopID(int faceID) { }

	internal int FaceGetMatID(int v) { }

	internal PlaneEx FaceGetPlane(int faceID) { }

	internal int FaceGetSmoothingMask(int v) { }

	internal bool FaceGetUnwrapFlag(int faceID) { }

	internal int FaceGetVertexNum(int faceID) { }

	internal int FaceHoleGetEntryLoopID(int faceHoleID) { }

	internal int FaceHoleGetFaceID(int faceHoleID) { }

	internal int FaceHoleGetNextHoleID(int faceHoleID) { }

	internal int FaceHoleGetPrevHoleID(int faceHoleID) { }

	internal EdEdge GetEdge(int edgeID) { }

	internal EdFace GetFace(int faceID) { }

	internal EdFaceHole GetFaceHole(int faceHoleID) { }

	internal EdLoop GetLoop(int loopID) { }

	internal EdUV GetUV(int uvID) { }

	internal EdVertex GetVertex(int vertexID) { }

	internal BoneWeight GetVertexBoneWeight(int inVertexID) { }

	internal int LoopGetEdgeID(int loopID) { }

	internal int LoopGetFaceHoleID(int loopID) { }

	internal int LoopGetFaceID(int loopID) { }

	internal int LoopGetLoopNextID(int loopID) { }

	internal int LoopGetLoopPrevID(int loopID) { }

	internal int LoopGetRadialNextID(int loopID) { }

	internal int LoopGetRadialPrevID(int loopID) { }

	internal int LoopGetUVID(int loopID) { }

	internal int LoopGetVertexID(int loopID) { }

	public void RecordArrayCapacity(EdMesh edMesh) { }

	public bool ResetCapaticy(EdMesh edMesh) { }

	public void Restore(EdMesh edMesh) { }

	public void SaveEdge(int edgeID, EdMesh edMesh) { }

	public void SaveFace(int inFaceID, EdMesh edMesh) { }

	public void SaveFaceHole(int inFaceHoleID, EdMesh edMesh) { }

	protected void SaveLoop(int inLoopID, EdMesh edMesh) { }

	public void SaveShelfEdge(int edgeID, EdMesh edMesh) { }

	public void SaveShelfFace(int inFaceID, EdMesh edMesh) { }

	public void SaveShelfFaceHole(int inFaceHoleID, EdMesh edMesh) { }

	protected void SaveShelfLoop(int inLoopID, EdMesh edMesh) { }

	public void SaveShelfUV(int inUVID, EdMesh edMesh) { }

	public void SaveShelfVertex(int vertexID, EdMesh edMesh) { }

	public void SaveUV(int inUVID, EdMesh edMesh) { }

	public void SaveVertex(int vertexID, EdMesh edMesh) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	public void UpdateModified(EdMesh edMesh, EdBuildHint hint) { }

	internal Vector2 UVGetUV(int uvID) { }

	internal int UVGetVertexID(int uvID) { }

	internal BoneWeight VertexGetBoneWeight(int vertexID) { }

	internal Color VertexGetColor(int vertexID) { }

	internal int VertexGetEdgeID(int vertexID) { }

	internal Vector3 VertexGetPos(int vertexID) { }

}

