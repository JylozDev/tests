namespace Tripolygon.UModelerX.Runtime;

public class FaceIDRenderer : IDRenderer
{
	private static FaceIDRenderer current; //Field offset: 0x0
	private Material editorMaterialFaceId; //Field offset: 0xC8
	private Shader faceIDShader; //Field offset: 0xD0

	public static FaceIDRenderer Current
	{
		 get { } //Length: 194
	}

	protected virtual Material EditorMaterialId
	{
		 get { } //Length: 232
	}

	protected virtual Shader IDShader
	{
		 get { } //Length: 215
	}

	public FaceIDRenderer() { }

	public static FaceIDRenderer get_Current() { }

	protected virtual Material get_EditorMaterialId() { }

	protected virtual Shader get_IDShader() { }

	public int PickFaceID(Camera cameraSceneView, Vector2 pos, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

	public Int32[] PickFaceIDs(Camera cameraSceneView, Rect rect, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

	public Int32[] PickFaceIDs(Camera cameraSceneView, Vector2 pos, float radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

	public Int32[] PickFaceIDs(Camera cameraSceneView, Vector2Int pos0, Vector2Int pos1, int radius, Transform transform, Mesh mesh, EdBuildVersion buildVersion, bool backfaceSelect) { }

}

