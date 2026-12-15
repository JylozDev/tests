namespace Game.Rendering.SceneTextureProvider;

public class SceneTextureProviderRenderPass : ScriptableRenderPass
{
	private readonly int _sceneTextureId; //Field offset: 0x60
	private Material _blitMaterial; //Field offset: 0x68

	public SceneTextureProviderRenderPass() { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void SetBlitMaterial(Material blitMaterial) { }

}

