namespace Tripolygon.UModelerX.Runtime;

public class EditorMeshes
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass81_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public Vector3[] edgesPoses; //Field offset: 0x18
		public Vector3[] vertexWeightPos; //Field offset: 0x20

		public <>c__DisplayClass81_0() { }

		internal void <BuildEdgeGeometry>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass82_0
	{
		public Vector3[] vertexWeightPos; //Field offset: 0x10
		public EdLoopPool loopPool; //Field offset: 0x18
		public Vector3[] loopWeightPosition; //Field offset: 0x20

		public <>c__DisplayClass82_0() { }

		internal void <BuildFace>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[Flags]
	internal enum DrawMode : int
	{
		None = 0,
		Vertex = 1,
		Edge = 2,
		Face = 4,
	}

	private class EdgeJoint
	{
		private Dictionary<Int32, Int32> parentJoint; //Field offset: 0x10
		private Dictionary<Int32, List`1<SectorEdge>> groupSectorEdges; //Field offset: 0x18

		public EdgeJoint() { }

		public void Clear() { }

		public int Find(int x) { }

		public Dictionary<Int32, List`1<SectorEdge>> GetGroupedPairs() { }

		public Dictionary<Int32, List`1<SectorEdge>> GetGroupedPairsSorted() { }

		public void Union(SectorEdge pairData) { }

	}

	internal enum EditorMeshIndex : int
	{
		Vertex = 0,
		Edge = 1,
		Face = 2,
		UVVertex = 3,
		UVEdge = 4,
		UVFace = 5,
		PaintingMesh = 6,
		AllOverlayMeshCount = 7,
	}

	private struct SectorEdge
	{
		public int edgeID; //Field offset: 0x0
		public int edgeNextID; //Field offset: 0x4
		public int loopID; //Field offset: 0x8
		public int loopNextID; //Field offset: 0xC
		public int anotherUVID; //Field offset: 0x10
		public int anotherNextUVID; //Field offset: 0x14

	}

	private static EdElemSelection nullSelection; //Field offset: 0x0
	public float WireframeThick; //Field offset: 0x10
	public float SelectedWireframeThick; //Field offset: 0x14
	public Color EdgeColor; //Field offset: 0x18
	public Color VertexColor; //Field offset: 0x28
	public Color HighlightColor; //Field offset: 0x38
	public Color SelectedColor; //Field offset: 0x48
	public Color SeamColor; //Field offset: 0x58
	public Color SharpEdgeColor; //Field offset: 0x68
	public float VertexOverlaySize; //Field offset: 0x78
	public bool SoftSelection; //Field offset: 0x7C
	public bool DisplayUVSeam; //Field offset: 0x7D
	public bool DisplaySharpEdge; //Field offset: 0x7E
	public bool ApplyAnimation; //Field offset: 0x7F
	public bool HideEdge; //Field offset: 0x80
	public bool HideVertex; //Field offset: 0x81
	public bool XRayMode; //Field offset: 0x82
	public Color UVVertexColor; //Field offset: 0x84
	public Color UVEdgeColor; //Field offset: 0x94
	public Color UVFaceColor; //Field offset: 0xA4
	public Color UVSelectedColor; //Field offset: 0xB4
	public Color UVHighlitedColor; //Field offset: 0xC4
	public Color UVSeamColor; //Field offset: 0xD4
	public Color UVSharedColor; //Field offset: 0xE4
	public float UVWireframeThickness; //Field offset: 0xF4
	public float UVSelectedWireframeThickness; //Field offset: 0xF8
	public float UVVertexOverlaySize; //Field offset: 0xFC
	private EditorMesh[] editorMeshes; //Field offset: 0x100
	private ComputeMesh computeMesh; //Field offset: 0x108
	public bool isInitialize; //Field offset: 0x120
	private DrawMode drawMode; //Field offset: 0x124
	private DrawMode highlightMode; //Field offset: 0x128
	public DrawMode softSelectionMode; //Field offset: 0x12C
	private DrawMode uvDrawMode; //Field offset: 0x130
	private DrawMode uvHighlightMode; //Field offset: 0x134
	private EdMesh edMesh; //Field offset: 0x138
	private EdElemSelection edElemSelection; //Field offset: 0x140

	private static EditorMeshes() { }

	public EditorMeshes() { }

	public void Build() { }

	public void Build(EdMesh edMesh, EdElemSelection edElemSelection) { }

	private void BuildEdge(EdMesh edMesh, EditorMesh editorEdgeMesh, EdElemSelection edElemSelection, bool hideEdgeSelection) { }

	public void BuildEdge(EdMesh edMesh, EdElemSelection edElemSelection) { }

	private void BuildEdgeGeometry(EdMesh edMesh, EditorMesh editorEdgeMesh, EdElemSelection edElemSelection, bool hideEdgeSelection) { }

	private void BuildFace(EdMesh edMesh, EditorMesh editorFaceMesh, EdElemSelection edElemSelection) { }

	public void BuildFace(EdMesh edMesh, EdElemSelection edElemSelection) { }

	private void BuildPaintingMesh(EdMesh edMesh, EditorMesh editorPaintingMesh, EdElemSelection edElemSelection) { }

	private void BuildPaintingMeshChecker(EditorMesh editorMesh, EdElemSelection edElemSelection, out EdBuildHint hint, out bool updateUVChannel, out int selectedMaterial) { }

	public void BuildUVEdge(EdMesh edMesh, EdElemSelection edElemSelection) { }

	private void BuildUVEdge(EdMesh edMesh, EditorMesh editorEdgeMesh, EdElemSelection edElemSelection) { }

	private void BuildUVEdgeGeometry(EdMesh edMesh, EditorMesh editorEdgeMesh, EdElemSelection edElemSelection) { }

	private void BuildUVFace(EdMesh edMesh, EditorMesh editorUVFaceMesh, EdElemSelection edElemSelection) { }

	public void BuildUVFace(EdMesh edMesh, EdElemSelection edElemSelection) { }

	private void BuildUVVersionChecker(EditorMesh editorMesh, EdElemSelection edElemSelection, int highlightID, out EdBuildHint hint, out bool updateSelection, out bool updateHightlight, out int selectedMaterial) { }

	private void BuildUVVertex(EdMesh edMesh, EditorMesh editorVertexMesh, EdElemSelection edElemSelection) { }

	public void BuildUVVertex(EdMesh edMesh, EdElemSelection edElemSelection) { }

	private void BuildUVVertexGeometry(EdMesh edMesh, EditorMesh editorVertexMesh, EdElemSelection edElemSelection) { }

	public void BuildVertex(EdMesh edMesh, EdElemSelection edElemSelection) { }

	private void BuildVertex(EdMesh edMesh, EditorMesh editorVertexMesh, EdElemSelection edElemSelection) { }

	private void BuildVertexGeometry(EdMesh edMesh, EditorMesh editorVertexMesh, EdElemSelection edElemSelection) { }

	public void Destroy() { }

	private void DrawEdge(Matrix4x4 transformMatrix) { }

	private void DrawFace(Matrix4x4 transformMatrix, bool backFaceFlag, bool xrayMode) { }

	private void DrawUVEdge(Matrix4x4 transformMatrix, Rect viewPort) { }

	private void DrawUVFace(Matrix4x4 transformMatrix) { }

	private void DrawUVPaintingEdge(Matrix4x4 transformMatrix, Rect viewPort, Color edgeColor, float toolbarHeight, float thickness) { }

	private void DrawUVVertex(Matrix4x4 transformMatrix, Rect viewPort) { }

	private void DrawVertex(Matrix4x4 transformMatrix) { }

	public ComputeMesh GetComputePickingMesh(EdElemSelection edElemSelection) { }

	public EditorMesh GetEditorMesh(EditorMeshIndex editorIndex) { }

	public Mesh GetPaintingMesh(EdMesh edMesh, EdElemSelection edElemSelection) { }

	public void Init() { }

	public void Render(Matrix4x4 tm, EdMesh edMesh, EdElemSelection edElemSelection, bool backFaceFlag = false, bool xrayMode = false) { }

	internal void ReplaceMode(DrawMode addDrawMode, DrawMode removeDrawMode) { }

	private void ResetSelectVersion() { }

	private void ResetVersion(EdBuildHint edBuildHint) { }

	internal void SetMode(DrawMode drawMode, DrawMode highlightMode = 0) { }

	public void SetOverlaySettings(Color vertexColor, Color edgeColor, Color highlightColor, Color selectedColor, Color seamColor, Color sharpEdgeColor, float wireframeThick, float selectedWireframeThick, float vertexOverlaySize, bool softSelection, bool displayUVSeam, bool displaySharpEdge, bool applyAnimation) { }

	internal void SetSoftSelection(DrawMode softSelection = 7) { }

	internal void SetUVMode(DrawMode drawMode, DrawMode highlightMode) { }

	public void SetUVOverlaySettings(Color uvVertexColor, Color uvEdgeColor, Color uvFaceColor, Color uvSelectedColor, Color uvHighlitedColor, Color uvSeamColor, Color uvSharedColor, float uvWireframeThickness, float uvSelectedWireframeThickness, float uvVertexOverlaySize) { }

	private Color SoftSelectionColor(float weight, float alpha) { }

	private Color32 SoftSelectionColor32(float weight, float alpha) { }

	private static bool UpdateAnimationOverlay(EdBuildHint hint) { }

	public void UVPaintingRender(Matrix4x4 transformMatrix, Rect viewPort, EdMesh edMesh, Color edgeColor, float toolbarHeight, float thickness) { }

	public void UVRender(Matrix4x4 tm, Rect viewPort, EdMesh edMesh, EdElemSelection edElemSelection) { }

	private Vector2Int UVToVector2Integer(Vector2 origin, float multiplier = 100000) { }

}

