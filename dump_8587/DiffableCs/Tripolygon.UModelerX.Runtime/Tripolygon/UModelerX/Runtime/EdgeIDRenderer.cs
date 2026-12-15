namespace Tripolygon.UModelerX.Runtime;

public class EdgeIDRenderer : IDRenderer
{
	private static EdgeIDRenderer current; //Field offset: 0x0
	private Material editorMaterialEdgeId; //Field offset: 0xC8
	private Shader edgeIDShader; //Field offset: 0xD0

	public static EdgeIDRenderer Current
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

	public EdgeIDRenderer() { }

	public static EdgeIDRenderer get_Current() { }

	protected virtual Material get_EditorMaterialId() { }

	protected virtual Shader get_IDShader() { }

	public int PickEdgeID(Camera cameraSceneView, Vector2 pos, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

	public Int32[] PickEdgeIDs(Camera cameraSceneView, Rect rect, IElemPickerMethods pickerMethods, bool backfaceSelect) { }

	public Int32[] PickEdgeIDs(Camera cameraSceneView, Vector2 pos, float radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

	public Int32[] PickEdgeIDs(Camera cameraSceneView, Vector2Int pos0, Vector2Int pos1, int radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

}

