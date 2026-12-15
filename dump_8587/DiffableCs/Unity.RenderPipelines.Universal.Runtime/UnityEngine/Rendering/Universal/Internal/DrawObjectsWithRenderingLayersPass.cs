namespace UnityEngine.Rendering.Universal.Internal;

internal class DrawObjectsWithRenderingLayersPass : DrawObjectsPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<RenderingLayersPassData, RasterGraphContext> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__2_0(RenderingLayersPassData data, RasterGraphContext context) { }

	}

	private class RenderingLayersPassData
	{
		internal PassData basePassData; //Field offset: 0x10
		internal MaskSize maskSize; //Field offset: 0x18

		public RenderingLayersPassData() { }

	}


	public DrawObjectsWithRenderingLayersPass(URPProfileId profilerTag, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, TextureHandle colorTarget, TextureHandle renderingLayersTexture, TextureHandle depthTarget, TextureHandle mainShadowsTexture, TextureHandle additionalShadowsTexture, MaskSize maskSize, uint batchLayerMask = 4294967295) { }

}

