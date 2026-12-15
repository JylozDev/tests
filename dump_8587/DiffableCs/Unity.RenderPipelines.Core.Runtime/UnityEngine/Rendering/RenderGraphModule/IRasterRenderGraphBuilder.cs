namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public interface IRasterRenderGraphBuilder : IRenderAttachmentRenderGraphBuilder, IBaseRenderGraphBuilder, IDisposable
{

	public void SetExtendedFeatureFlags(ExtendedFeatureFlags extendedFeatureFlags) { }

	public void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags = 1) { }

	public void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	public void SetRenderFunc(BaseRenderFunc<PassData, RasterGraphContext> renderFunc) { }

	public void SetShadingRateCombiner(ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	public void SetShadingRateFragmentSize(ShadingRateFragmentSize shadingRateFragmentSize) { }

	public void SetShadingRateImageAttachment(in TextureHandle tex) { }

}

