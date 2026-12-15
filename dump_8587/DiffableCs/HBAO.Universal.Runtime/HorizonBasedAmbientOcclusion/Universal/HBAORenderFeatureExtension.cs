namespace HorizonBasedAmbientOcclusion.Universal;

public static class HBAORenderFeatureExtension
{
	internal class HBAOContextItem : ContextItem
	{
		public TextureHandle HBAOResult; //Field offset: 0x10

		public HBAOContextItem() { }

		public virtual void Reset() { }

	}


	public static void BlitFullscreenTriangleWithoutMainTex(CommandBuffer cmd, RenderTargetIdentifier destination, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties, bool clearDestination) { }

	public static void BlitWithSourceIfNeeded(CommandBuffer cmd, TextureHandle source, RenderTargetIdentifier destination, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties, int mainTexPropertyID, bool useColorBleeding, bool showDebug) { }

	public static RenderTextureFormat GetSSAOFormat() { }

	public static void UseSourceTextureIfNeeded(IUnsafeRenderGraphBuilder builder, TextureHandle sourceTexture, bool passUsesLitAO, bool passUsesColorBleeding, bool passShowDebug) { }

}

