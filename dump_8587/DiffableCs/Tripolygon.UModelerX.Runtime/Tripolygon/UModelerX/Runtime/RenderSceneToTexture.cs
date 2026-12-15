namespace Tripolygon.UModelerX.Runtime;

public class RenderSceneToTexture : IDisposable
{

	internal Camera RenderCamera
	{
		internal get { } //Length: 30
	}

	internal RenderTexture RenderTexture
	{
		internal get { } //Length: 30
	}

	public RenderSceneToTexture() { }

	internal Camera get_RenderCamera() { }

	internal RenderTexture get_RenderTexture() { }

	public static RenderTextureFormat GetSupportRenderTextureFormat(RenderTextureFormat[] formatLists) { }

	public static TextureFormat GetSupportTextureFormat(TextureFormat[] formatLists) { }

	private override void System.IDisposable.Dispose() { }

}

