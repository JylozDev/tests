namespace Tripolygon.UModelerX.Runtime;

public class RenderTextureCustomShader : IDisposable
{

	internal Camera RenderCamera
	{
		internal get { } //Length: 30
	}

	internal RenderTexture RenderTexture
	{
		internal get { } //Length: 30
	}

	public RenderTextureCustomShader(Camera camera, Mesh mesh, Transform transform, Material material, Shader shader, string shaderTag, RenderTexture renderCaptureTexture, RenderTextureFormat renderTextureFormat, int cullMode) { }

	public RenderTextureCustomShader(Camera camera, Mesh mesh, Transform transform, Material material, Shader shader, string shaderTag, RenderTexture renderTexture) { }

	internal Camera get_RenderCamera() { }

	internal RenderTexture get_RenderTexture() { }

	private static GraphicsFormat GetRenderTextureToGraphicsFormat(RenderTextureFormat format) { }

	public static RenderTextureFormat GetSupportRenderTextureFormat(RenderTextureFormat[] formatLists) { }

	public static TextureFormat GetSupportTextureFormat(TextureFormat[] formatLists) { }

	private override void System.IDisposable.Dispose() { }

}

