namespace Tripolygon.UModelerX.Runtime;

public class EditorMesh
{
	public EdBuildVersion edBuildVersion; //Field offset: 0x10
	public Mesh editorMesh; //Field offset: 0x38
	public int SelectionVersion; //Field offset: 0x40
	public int SelectionUVChannel; //Field offset: 0x44
	public int HighlightID; //Field offset: 0x48
	public int EditorMeshCheckSelectedMaterial; //Field offset: 0x4C
	public int EditorMeshCheckUVChannelFilter; //Field offset: 0x50

	public EditorMesh() { }

	public void DrawMesh(Matrix4x4 transformMatrix, Material material, CompareFunction depthTest = 4, CullMode cullMode = 2) { }

	internal void ResetSelectVersion() { }

	internal void ResetVersion(EdBuildHint edBuildHint) { }

}

