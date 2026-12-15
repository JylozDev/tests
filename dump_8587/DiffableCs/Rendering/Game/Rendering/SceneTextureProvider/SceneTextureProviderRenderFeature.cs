namespace Game.Rendering.SceneTextureProvider;

public class SceneTextureProviderRenderFeature : ScriptableRendererFeature
{
	private SceneTextureProviderRenderPass _pass; //Field offset: 0x20

	public SceneTextureProviderRenderFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

}

