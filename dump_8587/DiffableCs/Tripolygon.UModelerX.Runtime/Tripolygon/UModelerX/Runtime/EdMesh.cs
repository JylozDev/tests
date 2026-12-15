namespace Tripolygon.UModelerX.Runtime;

public class EdMesh : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c__5
	{
		public static readonly <>c__5<T> <>9; //Field offset: 0x0
		public static Predicate<EdExtraPool> <>9__5_0; //Field offset: 0x0
		public static Predicate<EdExtraPool> <>9__5_1; //Field offset: 0x0

		private static <>c__5`1() { }

		public <>c__5`1() { }

		internal bool <RemoveExtraPool>b__5_0(EdExtraPool a) { }

		internal bool <RemoveExtraPool>b__5_1(EdExtraPool a) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass89_0
	{
		public HashSet<Int32> killVertexIDs; //Field offset: 0x0
		public HashSet<Int32> killEdgeIDs; //Field offset: 0x8
		public HashSet<Int32> killFaceIDs; //Field offset: 0x10
		public HashSet<Int32> killFaceHoleIDs; //Field offset: 0x18
		public HashSet<Int32> killLoopIDs; //Field offset: 0x20
		public HashSet<Int32> killUVIDs; //Field offset: 0x28
		public EdMesh <>4__this; //Field offset: 0x30
		public Dictionary<Int32, Int32> pendingUnwrap; //Field offset: 0x38

	}

	public byte autoHotspotUVChannel; //Field offset: 0x18
	public UModelerXHotspot autoHotspot; //Field offset: 0x20
	[SerializeField]
	private EdVertexPool vertexPool; //Field offset: 0x28
	[SerializeField]
	private EdEdgePool edgePool; //Field offset: 0x30
	[SerializeField]
	private EdLoopPool loopPool; //Field offset: 0x38
	[SerializeField]
	private EdFacePool facePool; //Field offset: 0x40
	[SerializeField]
	private EdFaceHolePool faceHolePool; //Field offset: 0x48
	[SerializeField]
	private EdUVPool uvPool; //Field offset: 0x50
	[SerializeReference]
	private List<EdExtraPool> extraPools; //Field offset: 0x58
	private Dictionary<Type, List`1<EdExtraPool>> extraPoolsDictionaryByPrimaryPool; //Field offset: 0x60
	[SerializeField]
	private EdNormalPool normalPool; //Field offset: 0x68
	[SerializeField]
	private EdBuildVersion buildVersion; //Field offset: 0x70
	public bool IsRiggingMesh; //Field offset: 0x98
	public int AutoGenerateSmoothNormalToUVChannel; //Field offset: 0x9C
	public byte AutoGenerateSmoothNormalVectorType; //Field offset: 0xA0
	[CompilerGenerated]
	private EdMeshIteratorCache <EdMeshIteratorCache>k__BackingField; //Field offset: 0xA8
	private EdMeshCache meshCache; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <AllowsBuildingAdjacency>k__BackingField; //Field offset: 0xB8
	private AABB boundBox; //Field offset: 0xBC
	private bool boundBoxCacheInvalidation; //Field offset: 0xD8
	private List<Int32> createFacesEdgeIDs; //Field offset: 0xE0

	public bool AllowsBuildingAdjacency
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public AABB BoundBox
	{
		 get { } //Length: 344
	}

	public EdBuildVersion BuildVersion
	{
		 get { } //Length: 159
	}

	public EdEdgePool EdgePool
	{
		 get { } //Length: 5
	}

	public private EdMeshIteratorCache EdMeshIteratorCache
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public List<EdExtraPool> ExtraPools
	{
		 get { } //Length: 5
	}

	public EdFaceHolePool FaceHolePool
	{
		 get { } //Length: 5
	}

	public EdFacePool FacePool
	{
		 get { } //Length: 5
	}

	public EdLoopPool LoopPool
	{
		 get { } //Length: 5
	}

	public EdMeshCache MeshCache
	{
		 get { } //Length: 121
	}

	public EdNormalPool NormalPool
	{
		 get { } //Length: 5
	}

	public EdUVPool UVPool
	{
		 get { } //Length: 5
	}

	public EdVertexPool VertexPool
	{
		 get { } //Length: 5
	}

	public EdMesh() { }

	[CompilerGenerated]
	private void <Recovery>g__LoopRecovery|89_6(int faceID, int faceHoleID, ref <>c__DisplayClass89_0 unnamed_param_2) { }

	[CompilerGenerated]
	private bool <Recovery>g__MarkKillEdge|89_1(int id, string reason, ref <>c__DisplayClass89_0 unnamed_param_2) { }

	[CompilerGenerated]
	private bool <Recovery>g__MarkKillFace|89_2(int id, string reason, ref <>c__DisplayClass89_0 unnamed_param_2) { }

	[CompilerGenerated]
	private bool <Recovery>g__MarkKillFaceHole|89_3(int id, string reason, ref <>c__DisplayClass89_0 unnamed_param_2) { }

	[CompilerGenerated]
	private bool <Recovery>g__MarkKillLoop|89_4(int id, string reason, ref <>c__DisplayClass89_0 unnamed_param_2) { }

	[CompilerGenerated]
	private bool <Recovery>g__MarkKillUV|89_5(int id, string reason, ref <>c__DisplayClass89_0 unnamed_param_2) { }

	[CompilerGenerated]
	private bool <Recovery>g__MarkKillVertex|89_0(int id, string reason, ref <>c__DisplayClass89_0 unnamed_param_2) { }

	private void AddExtraPoolDictionary(EdExtraPool extraPool) { }

	public void AddFaceBVH(int faceID) { }

	public void AddFaceBVH(List<Int32> faceIDs) { }

	public void AddHint(EdBuildHint inHint) { }

	private void Awake() { }

	public void BuildAdjacency() { }

	public void BuildBVH() { }

	private void CalculateBoundBox() { }

	public bool CheckAllDegenerateTriangles() { }

	public void ClearBoneWeights() { }

	public void ClearDead(bool disableUpdateCache = false) { }

	public EdMesh Clone(EdMesh destMesh, bool copyVersion = false, bool copyCache = false, bool disableUpdateCache = false) { }

	public EdMesh Copy(EdMesh destMesh) { }

	public int CreateEdge(int v0ID, int v1ID, int id, out bool outNewEdgeFlag) { }

	private int CreateEdgeForFaceOrHoleCreation(int v0ID, int v1ID, int edgeID, int indexInLoopEdgeIDs, Int32[] outLoopEdgeIDs, List<Int32> outNewEdgeIDs) { }

	public int CreateFace(Int32[] vertexIDs, Int32[] uvIDs) { }

	public int CreateFace(Int32[] vertexIDs, Int32[] uvIDs, int faceID, ReservedEdgeLoopIDs reservedIDs, out List<Int32>& outNewEdgeIDs, out Int32[] outLoopEdgeIDs) { }

	public int CreateFace(Int32[] vertexIDs, Int32[] uvIDs, Int32[] edgeIDs, int faceID, Int32[] reservedLoopIDs) { }

	public int CreateFace(List<Int32> vertexIDs, List<Int32> uvIDs) { }

	public int CreateFace(List<Int32> vertexIDs, List<Int32> uvIDs, List<Int32> edgeIDs, int faceID, List<Int32> reservedLoopIDs) { }

	public int CreateFaceHole(Int32[] vertexIDs, Int32[] uvIDs, int holeID, int faceID, ReservedEdgeLoopIDs reservedIDs, out List<Int32>& outNewEdgeIDs, out Int32[] outLoopEdgeIDs) { }

	public int CreateFaceHole(Int32[] vertexIDs, Int32[] uvIDs, int holeID, int faceID) { }

	private int CreateFaceHole(Int32[] vertexIDs, Int32[] uvIDs, int holeID, int faceID, Int32[] reservedLoopIDs) { }

	public int CreateLoop(int vertexID, int uvID, int edgeID, int faceID, int faceHoleID, int id) { }

	private Int32[] CreateNullUVs(Int32[] vertexIDs) { }

	public int CreateUV(Vector2 uv, int id) { }

	public Int32[] CreateUVs(Vector2[] uvs) { }

	private Int32[] CreateUVs(Int32[] vertexIDs) { }

	public int CreateVertex(Vector3 pos) { }

	public Int32[] CreateVertices(Vector3[] pos) { }

	public void DisableBoneWeights() { }

	public void DisableColors() { }

	public void Empty() { }

	public void EnableBoneWeights() { }

	public void EnableColors() { }

	public void ExtraPoolsClear() { }

	public void ExtraPoolsRemap(EdElemPoolIDMapper idMapper) { }

	public int FindEdgeID(int v0ID, int v1ID) { }

	[CompilerGenerated]
	public bool get_AllowsBuildingAdjacency() { }

	public AABB get_BoundBox() { }

	public EdBuildVersion get_BuildVersion() { }

	public EdEdgePool get_EdgePool() { }

	[CompilerGenerated]
	public EdMeshIteratorCache get_EdMeshIteratorCache() { }

	public List<EdExtraPool> get_ExtraPools() { }

	public EdFaceHolePool get_FaceHolePool() { }

	public EdFacePool get_FacePool() { }

	public EdLoopPool get_LoopPool() { }

	public EdMeshCache get_MeshCache() { }

	public EdNormalPool get_NormalPool() { }

	public EdUVPool get_UVPool() { }

	public EdVertexPool get_VertexPool() { }

	public EdEdge GetEdge(int id) { }

	public EdMesh GetEdMesh() { }

	public EdExtraPool GetExtraPool(Type poolType, bool allowCreate = true) { }

	public T GetExtraPool(bool allowCreate = true) { }

	public EdFace GetFace(int id) { }

	public EdFaceHole GetFaceHole(int id) { }

	public EdLoop GetLoop(int id) { }

	public ValueTuple<Single, Int32> GetPickedFaceDistance(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect) { }

	public EdUV GetUV(int id) { }

	public EdVertex GetVertex(int id) { }

	public void InvalidateCache() { }

	public void InvalidateCacheObsolete() { }

	public bool IsBoneWeightsDataEnabled() { }

	public bool IsBoneWeightsEnabled() { }

	public bool IsColorsEnabled() { }

	public bool IsEmpty() { }

	public bool IsRiggingMeshEnabled() { }

	public bool IsUsed() { }

	public void Join(EdMesh edMesh, Dictionary<Int32, Int32> materialOffset, Matrix4x4 transform) { }

	public void KillEdge(int id) { }

	public void KillEdgeExtraPool(int edgeID) { }

	public void KillFace(int id) { }

	public void KillFaceBVH(int faceID) { }

	public void KillFaceExtraPool(int faceID) { }

	public void KillFaceHole(int id) { }

	public void KillFaceHoleExtraPool(int faceHoleID) { }

	public void KillFacesBVH(List<Int32> faceIDs) { }

	public void KillLoop(int id) { }

	public void KillLoopExtraPool(int loopID) { }

	public void KillUV(int id) { }

	public void KillUVExtraPool(int uvID) { }

	public void KillVertex(int id) { }

	public void KillVertexExtraPool(int vertexID) { }

	public void MarkAllHints() { }

	public void MeshCacheBuild() { }

	public void ModifyEdgeBVH() { }

	public void ModifyFaceBVH(List<Int32> faceIDs) { }

	public void ModifyVertexBVH() { }

	public bool NeedMeshCacheBuild() { }

	public override void OnAfterDeserialize() { }

	private void OnAfterDeserializeExtraPools() { }

	public override void OnBeforeSerialize() { }

	public bool PickEdgeID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int edgeID) { }

	public bool PickFaceID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int faceID) { }

	public bool PickVertexID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int vertexID) { }

	public void Recovery() { }

	public void Refitting() { }

	public void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void RemoveExtraPool() { }

	internal void ResetArrayLastIndex() { }

	public void Restore(PartialEdMesh particalEdMesh) { }

	[CompilerGenerated]
	public void set_AllowsBuildingAdjacency(bool value) { }

	[CompilerGenerated]
	private void set_EdMeshIteratorCache(EdMeshIteratorCache value) { }

	public void SetBoneWeight(int vID, BoneWeight boneWeight) { }

	public void SetColor(int vID, Color color) { }

	public void SetFaceHoleUVs(int faceHoleID, int channelIndex, List<Int32> uvIDs) { }

	public void SetFaceUVs(int faceID, int channelIndex, List<Int32> uvIDs) { }

	public void UpdateAllLoopPosNormalUVs(EdBuildHint edBuildHint = 3) { }

}

