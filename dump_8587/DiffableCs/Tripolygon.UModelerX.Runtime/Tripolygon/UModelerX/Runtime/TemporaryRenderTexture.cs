namespace Tripolygon.UModelerX.Runtime;

public class TemporaryRenderTexture : IDisposable
{
	private RenderTexture renderTexture; //Field offset: 0x10

	public RenderTexture RenderTexture
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public TemporaryRenderTexture(RenderTexture sourceTexture) { }

	public TemporaryRenderTexture(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite = 2) { }

	public override void Dispose() { }

	public RenderTexture get_RenderTexture() { }

	public void set_RenderTexture(RenderTexture value) { }

}

