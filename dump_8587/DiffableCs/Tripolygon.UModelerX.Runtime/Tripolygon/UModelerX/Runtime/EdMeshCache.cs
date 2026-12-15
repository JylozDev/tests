namespace Tripolygon.UModelerX.Runtime;

public class EdMeshCache
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass129_0
	{
		public EdFacePool facePool; //Field offset: 0x10
		public EdMeshCache <>4__this; //Field offset: 0x18

		public <>c__DisplayClass129_0() { }

		internal void <UpdateAllTriangles>b__0(Tuple<Int32, Int32> range, ParallelLoopState faceState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass130_0
	{
		public EdFacePool facePool; //Field offset: 0x10
		public EdMeshCache <>4__this; //Field offset: 0x18

		public <>c__DisplayClass130_0() { }

		internal void <UpdateAllPlanes>b__0(Tuple<Int32, Int32> range, ParallelLoopState faceState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass137_0
	{
		public EdVertexPool vertexPool; //Field offset: 0x10
		public BoneWeight[] boneWeights; //Field offset: 0x18
		public Boolean[] AllBones; //Field offset: 0x20

		public <>c__DisplayClass137_0() { }

		internal void <UpdateBoneIndices>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopCacheState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass139_0
	{
		public EdMeshCache <>4__this; //Field offset: 0x10
		public EdEdgePool edgePool; //Field offset: 0x18
		public EdFacePool facePool; //Field offset: 0x20

		public <>c__DisplayClass139_0() { }

		internal bool <UpdateEdgeCache>b__0(int edgeID) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass139_1
	{
		public bool isOnlyEdge; //Field offset: 0x10
		public HashSet<Int32> edgeOnly; //Field offset: 0x18
		public EdEdgeFlagPool edgeSeamPool; //Field offset: 0x20
		public object edgeLock; //Field offset: 0x28
		public <>c__DisplayClass139_0 CS$<>8__locals1; //Field offset: 0x30

		public <>c__DisplayClass139_1() { }

		internal void <UpdateEdgeCache>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass140_0
	{
		public EdMeshCache <>4__this; //Field offset: 0x10
		public EdVertexPool vertexPool; //Field offset: 0x18
		public EdLoopPool loopPool; //Field offset: 0x20

		public <>c__DisplayClass140_0() { }

		internal void <UpdatePositionNormalCache>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

		internal bool <UpdatePositionNormalCache>b__2(int vertexID) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass140_1
	{
		public bool isOnlyVertex; //Field offset: 0x10
		public HashSet<Int32> vertexOnly; //Field offset: 0x18
		public object boundsLock; //Field offset: 0x20
		public <>c__DisplayClass140_0 CS$<>8__locals1; //Field offset: 0x28

		public <>c__DisplayClass140_1() { }

		internal void <UpdatePositionNormalCache>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass141_0
	{
		public EdLoopPool loopPool; //Field offset: 0x10
		public EdMeshCache <>4__this; //Field offset: 0x18

		public <>c__DisplayClass141_0() { }

		internal void <UpdateUVsCache>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass142_0
	{
		public EdLoopPool loopPool; //Field offset: 0x10
		public EdMeshCache <>4__this; //Field offset: 0x18

		public <>c__DisplayClass142_0() { }

		internal void <UpdateColorsCache>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass143_0
	{
		public EdLoopPool loopPool; //Field offset: 0x10
		public EdMeshCache <>4__this; //Field offset: 0x18
		public EdVertexPool vertexPool; //Field offset: 0x20

		public <>c__DisplayClass143_0() { }

		internal void <UpdateBoneWeightsCache>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass145_0
	{
		public EdMeshCache <>4__this; //Field offset: 0x10
		public EdVertexPool vertexPool; //Field offset: 0x18
		public Matrix4x4[] matrices; //Field offset: 0x20
		public object boundsLock; //Field offset: 0x28

		public <>c__DisplayClass145_0() { }

		internal void <UpdateAnimatedPositionCache>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass149_0
	{
		public EdLoopPool loopPool; //Field offset: 0x10
		public EdMeshCache <>4__this; //Field offset: 0x18
		public EdFacePool facePool; //Field offset: 0x20

		public <>c__DisplayClass149_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass149_1
	{
		public EdCustomNormalPool customNormalPool; //Field offset: 0x10
		public <>c__DisplayClass149_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass149_1() { }

		internal void <ExtraBuild>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass149_2
	{
		public UModelerXHotspot autoHotspot; //Field offset: 0x10
		public <>c__DisplayClass149_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass149_2() { }

		internal void <ExtraBuild>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass149_3
	{
		public EdFaceUVParamPool faceUVParamPool; //Field offset: 0x10
		public <>c__DisplayClass149_0 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass149_3() { }

		internal void <ExtraBuild>b__2(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass149_4
	{
		public EdFaceColorPool faceColorPool; //Field offset: 0x10
		public <>c__DisplayClass149_0 CS$<>8__locals4; //Field offset: 0x18

		public <>c__DisplayClass149_4() { }

		internal void <ExtraBuild>b__3(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass85_0
	{
		public EdMeshCache <>4__this; //Field offset: 0x10
		public EdFacePool facePool; //Field offset: 0x18

		public <>c__DisplayClass85_0() { }

		internal void <get_IsUnwrappedFaceCache>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	public static bool boneIndexDebug; //Field offset: 0x0
	private const int shorterQueueMax = 40; //Field offset: 0x0
	private static readonly float MaxDistance; //Field offset: 0x4
	private Int32[] vertexIsolateIDSortArray; //Field offset: 0x10
	private Dictionary<Int32, List`1<Int32>> isolateFaceIDs; //Field offset: 0x18
	private Int32[] faceIsolateIDArray; //Field offset: 0x20
	private Int32[] shorterQueue; //Field offset: 0x28
	private int shorterQueueCurrent; //Field offset: 0x30
	private EdBuildVersion islandCacheHint; //Field offset: 0x38
	private EdMesh edMesh; //Field offset: 0x60
	private EdBuildVersion buildVersion; //Field offset: 0x68
	public AABB bounds; //Field offset: 0x90
	public int VertexCacheSize; //Field offset: 0xAC
	public EdVertexHint[] VertexUpdateHint; //Field offset: 0xB0
	public List<Int32> OnlyVertices; //Field offset: 0xB8
	public int EdgeCacheSize; //Field offset: 0xC0
	public List<Int32> OnlyEdges; //Field offset: 0xC8
	public Boolean[] SharpEdge; //Field offset: 0xD0
	public EdEdgeHint[] EdgeUpdateHint; //Field offset: 0xD8
	public int LoopCacheSize; //Field offset: 0xE0
	public Vector3[] LoopPositions; //Field offset: 0xE8
	public Vector3[] LoopNormals; //Field offset: 0xF0
	public Vector3[] LoopVertexNormal; //Field offset: 0xF8
	public Vector2[][] LoopUVs; //Field offset: 0x100
	public Color[] LoopColors; //Field offset: 0x108
	public BoneWeight[] LoopBoneWeights; //Field offset: 0x110
	public EdLoopHint[] LoopUpdateHint; //Field offset: 0x118
	public Int32[] LoopUVRadial; //Field offset: 0x120
	public Int32[] UVLoopRadialStart; //Field offset: 0x128
	public int FaceCacheSize; //Field offset: 0x130
	private PlaneEx[] planes; //Field offset: 0x138
	private AABB[] boundBoxes; //Field offset: 0x140
	private AABB[] uvBoundBoxes; //Field offset: 0x148
	private EdFaceHint[] FaceUpdateHint; //Field offset: 0x150
	private Int32[] triangleIndices; //Field offset: 0x158
	private Int32[] vertexNums; //Field offset: 0x160
	private TriangleIndices[] nGonTriangleIndices; //Field offset: 0x168
	private Boolean[] uvPoolEnabled; //Field offset: 0x170
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvChannel", "faceIDs"})]
	private Dictionary<Int32, ValueTuple`2<Int32, List`1<Int32>>> uvIslandFaceIDs; //Field offset: 0x178
	private List<Int32>[] uvIslandIDByChannel; //Field offset: 0x180
	private Int32[][] faceUVIslandIDArray; //Field offset: 0x188
	public int UVCacheSize; //Field offset: 0x190
	private Int32[] uvIslandIDSortArray; //Field offset: 0x198
	private Int32[] uvFaceIDs; //Field offset: 0x1A0
	private Transform modelerTransform; //Field offset: 0x1A8
	private Transform animationRoot; //Field offset: 0x1B0
	private Transform skinnedMeshRendererRoot; //Field offset: 0x1B8
	private Transform[] bindBones; //Field offset: 0x1C0
	private Matrix4x4[] bindBonesPose; //Field offset: 0x1C8
	private Dictionary<Int32, Int32> bindBoneIndices; //Field offset: 0x1D0
	private EdBuildVersion animatedBuildVersion; //Field offset: 0x1D8
	private Vector3[] AnimatedVertexPositions; //Field offset: 0x200
	private Bounds animatedBounds; //Field offset: 0x208
	public bool CollectAnimatedBounds; //Field offset: 0x220
	public Boolean[] ExtraNormalUpdate; //Field offset: 0x228
	public Boolean[] ExtraHotspotUpdate; //Field offset: 0x230
	[Obsolete("안쓰는듯")]
	public Vector3[] FourTimesLoopPositions; //Field offset: 0x238
	private bool isUnwrappedFaceCache; //Field offset: 0x240
	private EdBuildVersion unwrappedFaceVersion; //Field offset: 0x248
	private bool isUpdated; //Field offset: 0x270
	private EdBuildVersion uvIsland; //Field offset: 0x278
	private EdBuildVersion edBuildVersion; //Field offset: 0x2A0
	private BVHNodeManager vertexNodeManager; //Field offset: 0x2C8
	private BVHNodeManager edgeNodeManager; //Field offset: 0x2D0
	private BVHNodeManager faceNodeManager; //Field offset: 0x2D8
	private BvhBuildHint bvhBuildHint; //Field offset: 0x2E0
	private Stopwatch watch; //Field offset: 0x2E8
	public Vector3 point; //Field offset: 0x2F0

	public Bounds AnimatedBounds
	{
		 get { } //Length: 27
	}

	public Transform AnimationRoot
	{
		 get { } //Length: 8
	}

	public Dictionary<Int32, Int32> BindBoneIndices
	{
		 get { } //Length: 8
	}

	public Transform[] BindBones
	{
		 get { } //Length: 8
	}

	public Matrix4x4[] BindBonesPose
	{
		 get { } //Length: 8
	}

	public AABB Bounds
	{
		 get { } //Length: 36
	}

	public List<BoundVolume> BVS
	{
		 get { } //Length: 30
	}

	public EdMesh EdMesh
	{
		 get { } //Length: 5
	}

	public Vector3[] GetAniamtedVertexPositions
	{
		 get { } //Length: 69
	}

	public bool IsUnwrappedFaceCache
	{
		 get { } //Length: 437
	}

	public bool IsUpdated
	{
		 get { } //Length: 8
	}

	public TriangleIndices[] NGonTriangleIndices
	{
		 get { } //Length: 8
	}

	public Transform SkinnedMeshRendererRoot
	{
		 get { } //Length: 8
	}

	public Int32[] TriangleIndices
	{
		 get { } //Length: 8
	}

	public int TriangleIndicesLength
	{
		 get { } //Length: 29
	}

	public Bounds UnityBounds
	{
		 get { } //Length: 172
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvChannel", "faceIDs"})]
	public Dictionary<Int32, ValueTuple`2<Int32, List`1<Int32>>> UVIslandFaceIDs
	{
		 get { } //Length: 8
	}

	public List<Int32>[] UVIslandIDsByChannel
	{
		 get { } //Length: 8
	}

	public Int32[] VertexNums
	{
		 get { } //Length: 8
	}

	private static EdMeshCache() { }

	public EdMeshCache(EdMesh inEdMesh) { }

	public void AddFaceBVH(int faceID) { }

	public void BuildBVH(EdMesh edMesh) { }

	public static void BuiltHintToElementHint(EdBuildHint edBuildHint, out EdVertexHint vertexHint, out EdLoopHint loopHint, out EdEdgeHint edgeHint, out EdFaceHint faceHint) { }

	private float CalculateScreenPointToEdgeDistance(Camera sceneCamera, Transform tm, int edgeID, Vector3 rayScreenPosition) { }

	private float CalculateScreenPointToPointDistance(Camera sceneCamera, Transform tm, int vertexID, Vector3 rayScreenPosition) { }

	private bool CheckFaceCache() { }

	public void Clear() { }

	public void ClearBoneIndices() { }

	public void Clone(EdMeshCache destMeshCache) { }

	public void CollectHitFaceIDs(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out List<Int32>& hitElements) { }

	private void CollectIsolate() { }

	private void CollectUVIslands() { }

	private void CopyArray(T[] source, out T[] dest) { }

	public bool DetectTransformHasChanged(bool hasChangedReset = false) { }

	private void ExtraBuild() { }

	public Bounds get_AnimatedBounds() { }

	public Transform get_AnimationRoot() { }

	public Dictionary<Int32, Int32> get_BindBoneIndices() { }

	public Transform[] get_BindBones() { }

	public Matrix4x4[] get_BindBonesPose() { }

	public AABB get_Bounds() { }

	public List<BoundVolume> get_BVS() { }

	public EdMesh get_EdMesh() { }

	public Vector3[] get_GetAniamtedVertexPositions() { }

	public bool get_IsUnwrappedFaceCache() { }

	public bool get_IsUpdated() { }

	public TriangleIndices[] get_NGonTriangleIndices() { }

	public Transform get_SkinnedMeshRendererRoot() { }

	public Int32[] get_TriangleIndices() { }

	public int get_TriangleIndicesLength() { }

	public Bounds get_UnityBounds() { }

	public Dictionary<Int32, ValueTuple`2<Int32, List`1<Int32>>> get_UVIslandFaceIDs() { }

	public List<Int32>[] get_UVIslandIDsByChannel() { }

	public Int32[] get_VertexNums() { }

	public ValueCollection<Int32, List<Int32>> GetAllIsolateFaceGroups() { }

	private static int GetAutoGenerateSmoothNormalUVChannel(int bitFlag) { }

	public AABB GetBoundBox(EdMesh edMesh, int id) { }

	public int GetFaceUVIslandID(int faceID, int uvChannel) { }

	public List<Int32> GetIsolateFaceIDs(int isolateID) { }

	public int GetIsolateID(int vertexID) { }

	public ValueTuple<Single, Int32> GetPickFaceDistance(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect) { }

	public PlaneEx GetPlane(int id, bool skipUpdate = false) { }

	private int GetProjectionAxis(Vector3 normal) { }

	private float GetSigned2DArea(Vector3[] vertices, int projectionAxis) { }

	public void GetTriangeIndexRange(int id, int index, ref Int32[] getTriangleIndices, int destIndex) { }

	public int GetTriangeIndexRange(int id, ref Int32[] getTriangleIndices, int getIndexOffset) { }

	public int GetTriangleCount(EdMesh edMesh, int id) { }

	public static void GetTriangulate(EdMesh edMesh, int faceID, out Int32[] stereoTriangles, out int outTriangleCount) { }

	public AABB GetUVBoundBox(int id, int uvChannel) { }

	public IList<Int32> GetUVIslands(EdMesh edMesh, int islandID) { }

	public int GetUVsUVIslandID(int uvID) { }

	public int GetVertexNum(EdMesh edMesh, int faceID) { }

	public void Initailize() { }

	private float Intersect(Camera sceneCamera, Transform tm, BVHNodeManager nodeManager, Ray ray, float maxDistance, bool cameraBasedSelect, bool backfaceSelect, int elementID) { }

	public void InvalidateAllCache() { }

	public void InvalidateAllFaceCache() { }

	public bool IsUVEnable(int channel) { }

	public void KillFaceBVH(int faceID) { }

	public void MarkAllFaceHints(EdFaceHint faceHint) { }

	public void MarkAllHints(EdBuildHint edBuildHint) { }

	public void MarkAllHintsAll() { }

	public void MarkHintEdge(int edgeID, EdEdgeHint markHint) { }

	public void MarkHintFace(int id, EdFaceHint invalidFlags = 255) { }

	public void MarkHintFaces(List<EdElemHeader> faceIDs) { }

	public void MarkHintFaces(HashSet<Int32> faceIDs, EdFaceHint faceHint) { }

	public void MarkHintLoop(int loopID, EdLoopHint markHint) { }

	public void MarkHintLoops(HashSet<Int32> loopIDs, EdLoopHint markHint = 255) { }

	public void MarkHintLoops(List<Int32> loopIDs, EdLoopHint markHint = 255) { }

	public void MarkHintLoops(List<EdElemHeader> loopIDs) { }

	public void MarkHintLoops(Int32[] loopIDs, EdLoopHint markHint = 255) { }

	public void MarkHintVertex(int vertexID, EdVertexHint markHint) { }

	public void MarkHintVerticesLoops(List<Int32> vertexIDs, EdLoopHint loopHint) { }

	public void MarkUpdateByFace(int faceID, EdVertexHint markVertexHint = 255, EdLoopHint markLoopHint = 255, EdEdgeHint edEdgeHint = 255) { }

	public void MeshCacheBuild() { }

	public void ModifyFaceBVH(List<Int32> faceIDs) { }

	public bool NeedUpdateCache() { }

	public bool PickEdgeID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int edgeID) { }

	public bool PickFaceID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int faceID) { }

	public bool PickVertexID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int vertexID) { }

	private ValueTuple<Single, Int32> RaycastRecur(Camera sceneCamera, Transform tm, BVHNodeManager nodeManager, int node, Ray ray, float maxDistance, bool cameraBasedSelect, bool backfaceSelect, int hitElementID) { }

	private void RaycastRecurAll(Camera sceneCamera, Transform tm, BVHNodeManager nodeManager, int node, Ray ray, float maxDistance, bool cameraBasedSelect, bool backfaceSelect, ref List<Int32>& hitElements) { }

	public void Refitting() { }

	private void ResetFaceIsolateSortArray() { }

	private void ResetUVSortArray() { }

	public void SetDirty(BvhBuildHint hint) { }

	public void SetEdMesh(EdMesh inEdMesh) { }

	public void SortedBoneWeight(int loopID, ref BoneWeight sortedBoneWeight) { }

	public void SyncAllCachePool() { }

	private void SyncEdgeCachePool() { }

	public void SyncFaceCachePool() { }

	private void SyncLoopCachePool() { }

	private void SyncUVCachePool() { }

	private void SyncVertexCachePool() { }

	private void UnionIsolateID(int isolateID, int vertexID1) { }

	private void UnionUVsUVIslandID(int uvID0IsalndID, int uvID1) { }

	public void UpdateAllCache() { }

	public void UpdateAllFaceCachces() { }

	public void UpdateAllIsolate() { }

	public void UpdateAllPlanes() { }

	public void UpdateAllTriangles() { }

	public void UpdateAllUVIslandNew() { }

	private bool UpdateAnimatedPositionCache() { }

	public void UpdateBoneIndices(Transform modelerTransform, Transform animationRoot, Transform skinnedMeshRootBone, Transform[] allBonesTransform, UMXTRS[] allBonesPoseTRS) { }

	private void UpdateBoneWeightsCache() { }

	public void UpdateBoundBox(int faceID) { }

	public void UpdateCache(EdBuildHint hint = 0) { }

	private void UpdateColorsCache() { }

	private void UpdateEdgeCache() { }

	public void UpdateFaceTriangle(int faceID) { }

	public void UpdatePlane(EdMesh edMesh, int id, PlaneEx hintPlane) { }

	public void UpdatePlane(int faceID) { }

	private void UpdatePlaneImpl(int id) { }

	public void UpdatePositionNormalCache() { }

	public void UpdateUVBoundBox(int faceID, int uvChannel) { }

	private void UpdateUVsCache() { }

}

