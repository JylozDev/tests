namespace Tripolygon.UModelerX.Runtime;

public class CustomRenderContext : IDisposable
{
	private static GameObject _cachedCameraObj; //Field offset: 0x0
	private static Camera _cachedCamera; //Field offset: 0x8
	private static CustomRenderContext current; //Field offset: 0x10
	public static IRenderTextureRenderer externalRenderer; //Field offset: 0x18
	private Camera renderCamera; //Field offset: 0x10
	private GameObject renderObject; //Field offset: 0x18
	private RenderTexture backupRenderTexture; //Field offset: 0x20
	private RenderTexture renderTexture; //Field offset: 0x28
	private int renderWidth; //Field offset: 0x30
	private int renderHeight; //Field offset: 0x34
	private bool temporaryRenderTexture; //Field offset: 0x38

	public static CustomRenderContext Current
	{
		 get { } //Length: 148
	}

	internal Camera RenderCamera
	{
		internal get { } //Length: 5
	}

	public int RenderHeight
	{
		 get { } //Length: 4
	}

	internal RenderTexture RenderTexture
	{
		internal get { } //Length: 5
	}

	public int RenderWidth
	{
		 get { } //Length: 4
	}

	public CustomRenderContext() { }

	public static CustomRenderContext get_Current() { }

	internal Camera get_RenderCamera() { }

	public int get_RenderHeight() { }

	internal RenderTexture get_RenderTexture() { }

	public int get_RenderWidth() { }

	public void RenderMesh(Mesh mesh, Transform transform, Material material, Shader shader, string shaderTag, RenderTexture renderTexture) { }

	public void RenderTextureEnd() { }

	public void SetCamera(Camera camera) { }

	public RenderTexture SetRenderTexture(RenderTextureFormat renderTextureFormat, RenderTexture renderTexture) { }

	public RenderTexture SetTemporaryRenderTexture(RenderTextureFormat renderTextureFormat) { }

	private override void System.IDisposable.Dispose() { }

}

