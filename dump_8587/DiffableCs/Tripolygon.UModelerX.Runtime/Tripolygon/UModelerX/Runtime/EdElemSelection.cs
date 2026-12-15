namespace Tripolygon.UModelerX.Runtime;

public class EdElemSelection : ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass136_0
	{
		public List<Int32> unselectedVertexIDs; //Field offset: 0x10
		public EdMesh edMesh; //Field offset: 0x18
		public List<Vector3> selectedVertexPos; //Field offset: 0x20
		public float selectionRangeExp; //Field offset: 0x28
		public List<Single> unselectedVertexDistance; //Field offset: 0x30
		public float selectionRange; //Field offset: 0x38
		public object hashLock; //Field offset: 0x40
		public EdElemSelection <>4__this; //Field offset: 0x48

		public <>c__DisplayClass136_0() { }

		internal void <UpdateSoftSelection>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass137_0
	{
		public EdElemSelection <>4__this; //Field offset: 0x10
		public List<Int32> keys; //Field offset: 0x18
		public object hashLock; //Field offset: 0x20

		public <>c__DisplayClass137_0() { }

		internal void <UpdateSoftSelectionFaceEdge>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass141_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public Int32[] faceIDs; //Field offset: 0x18
		public EdElemSelection <>4__this; //Field offset: 0x20
		public HashSet<Int32> loopHash; //Field offset: 0x28
		public Boolean[] selectedFaceIDs; //Field offset: 0x30

		public <>c__DisplayClass141_0() { }

		internal void <SyncUVSelectionToMesh>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass153_0
	{
		public EdMesh edMesh; //Field offset: 0x10

		public <>c__DisplayClass153_0() { }

		internal bool <DeserializeSelection>b__0(int vertexID) { }

		internal bool <DeserializeSelection>b__1(int edgeID) { }

		internal bool <DeserializeSelection>b__2(int faceID) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public Int32[] faceIDs; //Field offset: 0x18
		public EdElemSelection <>4__this; //Field offset: 0x20
		public Boolean[] selectedFaceIDs; //Field offset: 0x28
		public Boolean[] selectedEdgeIDs; //Field offset: 0x30
		public Boolean[] selectedVertexIDs; //Field offset: 0x38
		public Boolean[] selectedUVIDs; //Field offset: 0x40
		public Boolean[] selectedLoopIDs; //Field offset: 0x48

		public <>c__DisplayClass65_0() { }

		internal void <SelectFaces>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private static EventHandler SelectionChanged; //Field offset: 0x0
	private readonly HashSet<Int32> vertexIDs; //Field offset: 0x10
	private readonly HashSet<Int32> edgeIDs; //Field offset: 0x18
	private readonly HashSet<Int32> faceIDs; //Field offset: 0x20
	private readonly HashSet<Int32> loopIDs; //Field offset: 0x28
	private readonly HashSet<Int32> uvIDs; //Field offset: 0x30
	private readonly HashSet<Int32> sharedUVIDs; //Field offset: 0x38
	private readonly HashSet<Int32> sharedLoopIDs; //Field offset: 0x40
	private HashSet<Int32> duplicateLoopIDs; //Field offset: 0x48
	private readonly HashSet<Int32> uvFaceFilterIDs; //Field offset: 0x50
	private Dictionary<Int32, Single> softSelectionWeightVertexIDs; //Field offset: 0x58
	private HashSet<Int32> affectSoftSelectionEdgeIDs; //Field offset: 0x60
	private HashSet<Int32> affectSoftSelectionFaceIDs; //Field offset: 0x68
	private bool isDirty; //Field offset: 0x70
	public int SelectionVersion; //Field offset: 0x74
	public int HighlightVertexID; //Field offset: 0x78
	public int HighlightEdgeID; //Field offset: 0x7C
	public int HighlightFaceID; //Field offset: 0x80
	public int HighlightUVID; //Field offset: 0x84
	public int HighlightUVLoopID; //Field offset: 0x88
	public int HighlightUVFaceID; //Field offset: 0x8C
	public bool IsUVFaceSelection; //Field offset: 0x90
	public bool IsRiggingSelection; //Field offset: 0x91
	private readonly HashSet<Int32> FilterVertexIDs; //Field offset: 0x98
	private readonly HashSet<Int32> FilterEdgeIDs; //Field offset: 0xA0
	private readonly HashSet<Int32> FilterFaceIDs; //Field offset: 0xA8
	public int UVMaterial; //Field offset: 0xB0
	[SerializeField]
	private int uvChannel; //Field offset: 0xB4
	private bool SyncSerialize; //Field offset: 0xB8
	[SerializeField]
	private List<Int32> serializeVertexIDs; //Field offset: 0xC0
	[SerializeField]
	private List<Int32> serializeEdgeIDs; //Field offset: 0xC8
	[SerializeField]
	private List<Int32> serializeFaceIDs; //Field offset: 0xD0
	private UModelerXEditableMesh modeler; //Field offset: 0xD8
	[CompilerGenerated]
	private EdMeshElemType <MainElemType>k__BackingField; //Field offset: 0xE0
	private bool updateSharedUV; //Field offset: 0xE4
	private EdMesh edMesh; //Field offset: 0xE8

	public static event EventHandler SelectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public HashSet<Int32> AffectSoftSelectionEdgeIDs
	{
		 get { } //Length: 5
	}

	public HashSet<Int32> AffectSoftSelectionFaceIDs
	{
		 get { } //Length: 5
	}

	protected HashSet<Int32> EdgeIDs
	{
		 get { } //Length: 5
	}

	protected HashSet<Int32> FaceIDs
	{
		 get { } //Length: 5
	}

	public EdMeshElemType MainElemType
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[IsReadOnly]
	public HashSet<Int32>& SelectedDuplicateLoopIDs
	{
		 get { } //Length: 26
	}

	[IsReadOnly]
	public HashSet<Int32>& SelectedLoopIDs
	{
		 get { } //Length: 5
	}

	[IsReadOnly]
	public HashSet<Int32>& SelectedSharedLoopIDs
	{
		 get { } //Length: 26
	}

	[IsReadOnly]
	public HashSet<Int32>& SelectedSharedUVIDs
	{
		 get { } //Length: 26
	}

	[IsReadOnly]
	public HashSet<Int32>& SelectedUVIDs
	{
		 get { } //Length: 5
	}

	public Dictionary<Int32, Single> SoftSelectionWeightVertexIDs
	{
		 get { } //Length: 5
	}

	public int UVChannel
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public HashSet<Int32> UVFaceFilterIDs
	{
		 get { } //Length: 5
	}

	protected HashSet<Int32> VertexIDs
	{
		 get { } //Length: 5
	}

	public EdElemSelection() { }

	[CompilerGenerated]
	public static void add_SelectionChanged(EventHandler value) { }

	public AABB CalculateAABB() { }

	public Vector3 CalculateCenterPos() { }

	public Vector2 CalculateCenterUV() { }

	public AABB CalculateUVAABB() { }

	public void ClearSelectedIDs() { }

	public void ClearSoftSelectedVertexIDs() { }

	public EdElemSelection Clone(EdElemSelection destSelection = null) { }

	public bool ContainsEdge(int edgeID) { }

	public bool ContainsEdges(Int32[] inEdgeIDs) { }

	public bool ContainsFace(int faceID) { }

	public bool ContainsFaces(Int32[] inFaceIDs) { }

	public bool ContainsSharedUV(int sharedUVID) { }

	public bool ContainsSharedUVs(Int32[] inSharedUVIDs) { }

	public bool ContainsUV(int uvID) { }

	public bool ContainsUVs(Int32[] inUVIDs) { }

	public bool ContainsVertex(int vertexID) { }

	public bool ContainsVertices(Int32[] inVertexIDs) { }

	public void CopyHightlight(EdElemSelection destSelection) { }

	public void CopySelection(EdElemSelection destSelection) { }

	private int CountSelectedEdgesAroundVertex(int vertexID) { }

	private int CountSelectedFacesAroundEdge(int edgeID) { }

	public void DeselectAll() { }

	public void DeselectEdge(int edgeID) { }

	public void DeselectEdgeOnly(int edgeID) { }

	public void DeselectEdgeUV(int edgeID) { }

	public void DeselectFace(int faceID) { }

	public void DeselectFaceOnly(int faceID) { }

	public void DeselectFaceUV(int faceID) { }

	private void DeselectLoopOnly(int loopID) { }

	public void DeselectUV(int uvID) { }

	public void DeselectUVOnly(int uvID) { }

	public void DeselectVertex(int vertexID) { }

	public void DeselectVertexOnly(int vertexID) { }

	public void DeselectVertexUV(int vertexID) { }

	private void DeserializeSelection(EdMesh edMesh) { }

	public HashSet<Int32> get_AffectSoftSelectionEdgeIDs() { }

	public HashSet<Int32> get_AffectSoftSelectionFaceIDs() { }

	protected HashSet<Int32> get_EdgeIDs() { }

	protected HashSet<Int32> get_FaceIDs() { }

	[CompilerGenerated]
	public EdMeshElemType get_MainElemType() { }

	public HashSet<Int32>& get_SelectedDuplicateLoopIDs() { }

	public HashSet<Int32>& get_SelectedLoopIDs() { }

	public HashSet<Int32>& get_SelectedSharedLoopIDs() { }

	public HashSet<Int32>& get_SelectedSharedUVIDs() { }

	public HashSet<Int32>& get_SelectedUVIDs() { }

	public Dictionary<Int32, Single> get_SoftSelectionWeightVertexIDs() { }

	public int get_UVChannel() { }

	public HashSet<Int32> get_UVFaceFilterIDs() { }

	protected HashSet<Int32> get_VertexIDs() { }

	public override int GetCurrentMaterialIndex() { }

	public override EdMesh GetEdMesh() { }

	public List<Int32> GetHistoryFaceIDs() { }

	public Vector3 GetLastElementPos() { }

	public UModelerXEditableMesh GetModeler() { }

	public List<Int32> GetSelectedEdgeIDs() { }

	public List<Int32> GetSelectedFaceIDs() { }

	public List<Int32> GetSelectedLoopIDs() { }

	public List<Int32> GetSelectedSharedLoopIDs() { }

	public List<Int32> GetSelectedSharedUVIDs() { }

	public List<Int32> GetSelectedUVFaceIDs() { }

	public List<Int32> GetSelectedUVIDs() { }

	public List<Int32> GetSelectedUVIslandIDs() { }

	public List<Int32> GetSelectedVertexIDs() { }

	public Dictionary<Int32, Single> GetSoftSelectedDistance() { }

	private void InvalidateUV() { }

	public bool IsEmpty() { }

	public bool IsIdentical(EdMeshElemType elemType, int elemID) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	protected override void OnSelectionChanged(EventArgs e) { }

	private void OnUVChannelChanged() { }

	[CompilerGenerated]
	public static void remove_SelectionChanged(EventHandler value) { }

	public void SelectEdge(int edgeID) { }

	public void SelectEdgeOnly(int edgeID) { }

	public void SelectEdgeUV(int edgeID) { }

	public void SelectElements(IEnumerable<Int32> faceIDs) { }

	public void SelectFace(int faceID) { }

	public void SelectFaceOnly(int faceID) { }

	public void SelectFaces(Int32[] faceIDs) { }

	public void SelectFaceUV(int faceID) { }

	public void SelectLoopOnly(int loopID) { }

	public void SelectUV(int uvID) { }

	public void SelectUVOnly(int uvID) { }

	public void SelectVertex(int vertexID) { }

	public void SelectVertexOnly(int vertexID) { }

	public void SelectVertexUV(int vertexID) { }

	[CompilerGenerated]
	public void set_MainElemType(EdMeshElemType value) { }

	public void set_UVChannel(int value) { }

	public void SetDirty() { }

	public void SetEdMesh(EdMesh edMesh) { }

	public void SetHighlightEdgeID(int edgeID = -1) { }

	public void SetHighlightFaceID(int faceID = -1) { }

	public void SetHighlightUVFaceID(int faceID = -1) { }

	public void SetHighlightUVID(int uvID = -1) { }

	public void SetHighlightUVLoopID(int loopID = -1) { }

	public void SetHighlightVertexID(int vertexID = -1) { }

	public override void SetModeler(UModelerXEditableMesh inModeler) { }

	public void SyncLoopToFace() { }

	public void SyncLoopToUV() { }

	public void SyncMeshToUVSelection() { }

	public void SyncUVSelectionToMesh(HashSet<Int32> loopHash) { }

	public void SyncUVToLoop() { }

	public void UpdateSelection() { }

	private void UpdateSharedUV() { }

	public bool UpdateSoftSelection(bool isSoftSelection, AnimationCurve softSelectionCurve, float selectionRange) { }

	public void UpdateSoftSelectionFaceEdge() { }

}

