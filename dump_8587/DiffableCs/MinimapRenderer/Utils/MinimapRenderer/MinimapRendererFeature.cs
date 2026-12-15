namespace Utils.MinimapRenderer;

public class MinimapRendererFeature : ScriptableRendererFeature
{
	private MinimapRenderPass _minimapRenderPass; //Field offset: 0x20

	public MinimapRendererFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	public void Initialize(RenderTexture minimapRenderTexture, Camera minimapCamera, Renderer[] mapMeshes, MinimapRenderersModel minimapRenderersModel, Rect minimapBorderRect) { }

}

