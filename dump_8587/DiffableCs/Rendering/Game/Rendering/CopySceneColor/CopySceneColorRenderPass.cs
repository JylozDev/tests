namespace Game.Rendering.CopySceneColor;

public class CopySceneColorRenderPass : CopyColorPass
{

	public CopySceneColorRenderPass(RenderPassEvent evt, Material samplingMaterial, Material copyColorMaterial) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

