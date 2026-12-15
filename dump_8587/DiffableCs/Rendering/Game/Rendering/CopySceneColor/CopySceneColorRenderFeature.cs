namespace Game.Rendering.CopySceneColor;

public class CopySceneColorRenderFeature : ScriptableRendererFeature
{
	private CopySceneColorRenderPass _copySceneColorRenderPass; //Field offset: 0x20

	public CopySceneColorRenderFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

}

