namespace Tripolygon.UModelerX.Editor.Modelings;

public class Boolean2DCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		public Boolean2DCommand <>4__this; //Field offset: 0x10
		public EdEdgePool edgePool; //Field offset: 0x18

		public <>c__DisplayClass62_0() { }

		internal bool <CollectBoolean>b__0(int a) { }

	}

	private HashSet<Int32> intersectEdges; //Field offset: 0x68
	private List<Boolean2DFace> BooleanFaces; //Field offset: 0x70
	private HashSet<Int32> BooleanFaceIDs; //Field offset: 0x78
	private List<Boolean2DFace> ClippingFaces; //Field offset: 0x80
	private HashSet<Int32> ClippingFaceIDs; //Field offset: 0x88
	private HashSet<Int32> AffectFaceIDs; //Field offset: 0x90
	private HashSet<Int32> AffectFaceHoleIDs; //Field offset: 0x98
	private HashSet<Int32> AffectEdgeIDs; //Field offset: 0xA0
	private HashSet<Int32> KillVertexIDs; //Field offset: 0xA8
	private HashSet<Int32> KillFaceIDs; //Field offset: 0xB0
	private HashSet<Int32> KillEdgeIDs; //Field offset: 0xB8
	private HashSet<Int32> KillFaceHoleIDs; //Field offset: 0xC0
	private HashSet<Int32> IntersectClippingFaces; //Field offset: 0xC8
	private bool RemoveBooleanFace; //Field offset: 0xD0
	private Dictionary<Int32, List`1<EdgePair>> IntersectEdgeSplitVertices; //Field offset: 0xD8
	private List<Vector3> NewVertexPoses; //Field offset: 0xE0
	private Int32[] NewVertexIDs; //Field offset: 0xE8
	private Int32[] NewUVIDs; //Field offset: 0xF0
	private List<List`1<Int32>> NewFaces; //Field offset: 0xF8
	private List<Byte> NewFacesUVChannel; //Field offset: 0x100
	private List<Int32> NewFaceAffectFaceIDs; //Field offset: 0x108
	private List<Int32> BackupFaceIDs; //Field offset: 0x110
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceIndex", "vertexList", "affectFaceID"})]
	private List<ValueTuple`3<Int32, List`1<Int32>, Int32>> NewFaceHoles; //Field offset: 0x118
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceBackupID", "loopBackupID"})]
	private List<ValueTuple`2<Int32, List`1<Int32>>> NewAffectFaces; //Field offset: 0x120
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceIndex", "loopBackupID"})]
	private List<ValueTuple`2<Int32, List`1<Int32>>> NewAffectFaceHoles; //Field offset: 0x128
	private Dictionary<Int32, BarycentricCoords> barycentricCoords; //Field offset: 0x130
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceID", "VertexID", "uvChannel"})]
	private Dictionary<ValueTuple`3<Int32, Int32, Int32>, Int32> UVDictionary; //Field offset: 0x138
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceID", "newVertex", "uvChannel"})]
	private Dictionary<ValueTuple`3<Int32, Int32, Int32>, Int32> NewUVDictionary; //Field offset: 0x140
	private Dictionary<Int32, HashSet`1<Int32>> NewUVChecker; //Field offset: 0x148
	private List<Vector2> NewUVs; //Field offset: 0x150
	public Dictionary<Int32, Int32> TransAffectFaceIDs; //Field offset: 0x158
	private Dictionary<Int32, Int32> VertexIndexer; //Field offset: 0x160
	[SerializeReference]
	public IBoolean2DShelf newFacesCommand; //Field offset: 0x168
	[SerializeField]
	public int newFacesIndex; //Field offset: 0x170
	[SerializeField]
	public Int32[] FaceIDs; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private bool <IsGlue>k__BackingField; //Field offset: 0x180
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceIndex", "paths", "area"})]
	private List<ValueTuple`3<Int32, Paths64, Double>> createCacheOuter; //Field offset: 0x188
	private List<Path64> createCacheInner; //Field offset: 0x190
	private Boolean2DData boolean2DData; //Field offset: 0x198
	private Paths64 clippingFaces; //Field offset: 0x1A0
	private Paths64 booleanFaces; //Field offset: 0x1A8
	private AABB2D newAABB; //Field offset: 0x1B0
	private PlaneEx planeEx; //Field offset: 0x1D8
	private HashSet<EdEdgeKey> booleanAllEdges; //Field offset: 0x288
	private HashSet<EdEdgeKey> booleanRecreateEdges; //Field offset: 0x290
	private Dictionary<Int32, List`1<ValueTuple`2<Int32, Int32>>> edgeGraph; //Field offset: 0x298
	private HashSet<Int32> backupLoopRadials; //Field offset: 0x2A0

	public bool IsGlue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Boolean2DCommand() { }

	private void AddAffectFaces(int faceID, HashSet<Int32> exceptKillVertices) { }

	private void AddBarycentric(int faceID) { }

	private void AddBooleanFaces(Paths64 facesPaths, int affectFaceID, bool isReverse, HashSet<Int32> exceptKillVertices) { }

	private void AddFaceUVDictionary(int faceID) { }

	private void AddIntersectVertex(int clippingEdgeVertexID0, int clippingEdgeVertexID1, int newVertexID) { }

	private void AddNewUVCoord(int faceID, int vertexID, int uvChannel, ValueTuple<Vector3, Int32> barycentricCoord, BarycentricCoords barycentricCoords) { }

	public void Assign(bool IsGlue, IBoolean2DShelf newFacesCommand, int newFacesIndex = 0, bool RemoveBooleanFace = false) { }

	public void Assign(bool IsGlue, Int32[] faceIDs, bool RemoveBooleanFace = false) { }

	private void CollectBackup() { }

	private void CollectBoolean() { }

	private bool CollectMergeAndSplitElements() { }

	private void CollectUVs() { }

	private void CreateAffectFaces() { }

	private void CreateBooleanFaces() { }

	[CompilerGenerated]
	public bool get_IsGlue() { }

	private int GetAffectFaceIDClippingUVCheck(Paths64 facesPaths, int affectFaceID) { }

	private void GetSplitData(int faceLoopIndex, int backupLoopID, ref EdLoop loop, ref List<Int32>& affectFaceVertex, ref List<ValueTuple`2<Int32, List`1<Int32>>>& affectFaceUVs) { }

	private int GetUVID(int faceID, int vertexData, int uvChannel) { }

	private Vector2Long GetVertex(int vertexIndex) { }

	private int GetVertexID(int vertexData) { }

	private List<Int32> ReconstructPath(Dictionary<Int32, Int32> parent, int end) { }

	[CompilerGenerated]
	public void set_IsGlue(bool value) { }

	protected virtual void SetShelfStageClear(ShelfStage inShelfStage) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

