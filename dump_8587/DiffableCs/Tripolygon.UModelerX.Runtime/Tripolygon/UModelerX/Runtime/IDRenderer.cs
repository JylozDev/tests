namespace Tripolygon.UModelerX.Runtime;

public abstract class IDRenderer
{
	[CompilerGenerated]
	private struct <>c__DisplayClass27_0
	{
		public HashSet<Int32> resultColor; //Field offset: 0x0
		public int centerID; //Field offset: 0x8

	}

	private static RenderTextureFormat[] IDRenderFormats; //Field offset: 0x0
	private static RenderTextureFormat idRenderFormat; //Field offset: 0x8
	protected static Texture2D readIDTexture1x1; //Field offset: 0x10
	protected Matrix4x4 localToWorldMatrix; //Field offset: 0x10
	protected Mesh idRenderMesh; //Field offset: 0x50
	protected RenderTexture renderCaptureTexture; //Field offset: 0x58
	protected EdBuildVersion buildVersion; //Field offset: 0x60
	protected Vector3 position; //Field offset: 0x88
	protected Quaternion rotation; //Field offset: 0x94
	protected float fieldOfView; //Field offset: 0xA4
	protected bool orthographic; //Field offset: 0xA8
	protected float nearClipPlane; //Field offset: 0xAC
	protected float farClipPlane; //Field offset: 0xB0
	protected float orthographicSize; //Field offset: 0xB4
	protected bool backfaceSelect; //Field offset: 0xB8
	protected int renderWidth; //Field offset: 0xBC
	protected int renderHeight; //Field offset: 0xC0

	internal bool BackfaceSelect
	{
		internal get { } //Length: 8
	}

	protected abstract Material EditorMaterialId
	{
		 get { } //Length: 0
	}

	private static RenderTextureFormat IDRenderFormat
	{
		private get { } //Length: 186
	}

	protected abstract Shader IDShader
	{
		 get { } //Length: 0
	}

	internal RenderTexture RenderTextureCapture
	{
		internal get { } //Length: 5
	}

	internal bool supportRender
	{
		internal get { } //Length: 101
	}

	private static IDRenderer() { }

	protected IDRenderer() { }

	[CompilerGenerated]
	internal static void <GetIDs>g__AddColor|27_0(Color32 color, ref <>c__DisplayClass27_0 unnamed_param_1) { }

	protected bool CheckRefreshRender(Camera cameraSceneView, Mesh mesh, Transform transform, EdBuildVersion buildVersion, bool backfaceSelect) { }

	internal bool get_BackfaceSelect() { }

	protected abstract Material get_EditorMaterialId() { }

	private static RenderTextureFormat get_IDRenderFormat() { }

	protected abstract Shader get_IDShader() { }

	internal RenderTexture get_RenderTextureCapture() { }

	internal bool get_supportRender() { }

	protected Int32[] GetIDs(Rect captureRect) { }

	protected Int32[] GetIDs(Vector2 pos, float radius) { }

	protected Int32[] GetIDs(Vector2Int pos0, Vector2Int pos1, int radius) { }

	protected void RenderID(Camera cameraSceneView, Mesh mesh, Transform transform, EdBuildVersion buildVersion, bool backfaceSelect) { }

}

