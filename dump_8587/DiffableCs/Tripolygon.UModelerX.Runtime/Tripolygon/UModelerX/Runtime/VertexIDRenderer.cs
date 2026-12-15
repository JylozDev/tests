namespace Tripolygon.UModelerX.Runtime;

public class VertexIDRenderer : IDRenderer
{
	private static VertexIDRenderer current; //Field offset: 0x0
	private Material editorMaterialVertexId; //Field offset: 0xC8
	private Shader vertexIDShader; //Field offset: 0xD0

	public static VertexIDRenderer Current
	{
		 get { } //Length: 194
	}

	protected virtual Material EditorMaterialId
	{
		 get { } //Length: 232
	}

	protected virtual Shader IDShader
	{
		 get { } //Length: 274
	}

	public VertexIDRenderer() { }

	public static VertexIDRenderer get_Current() { }

	protected virtual Material get_EditorMaterialId() { }

	protected virtual Shader get_IDShader() { }

	public int PickVertexID(Camera cameraSceneView, Vector2 pos, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

	public Int32[] PickVertexIDs(Camera cameraSceneView, Rect rect, IElemPickerMethods elemPickerMethods, bool backfaceSelect) { }

	public Int32[] PickVertexIDs(Camera cameraSceneView, Vector2 pos, float radius, IElemPickerMethods elemPickerMethods, bool backfaceSelect) { }

	public Int32[] PickVertexIDs(Camera cameraSceneView, Vector2Int pos0, Vector2Int pos1, int radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

}

