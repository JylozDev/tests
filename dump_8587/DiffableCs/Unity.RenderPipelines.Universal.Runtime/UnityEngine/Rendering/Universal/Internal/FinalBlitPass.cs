namespace UnityEngine.Rendering.Universal.Internal;

public class FinalBlitPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__15_0(PassData data, RasterGraphContext context) { }

	}

	private struct BlitMaterialData
	{
		public Material material; //Field offset: 0x0
		public int nearestSamplerPass; //Field offset: 0x8
		public int bilinearSamplerPass; //Field offset: 0xC

	}

	private static class BlitPassNames
	{
		public const string NearestSampler = "NearestDebugDraw"; //Field offset: 0x0
		public const string BilinearSampler = "BilinearDebugDraw"; //Field offset: 0x0

	}

	private enum BlitType : int
	{
		Core = 0,
		HDR = 1,
		Count = 2,
	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal TextureHandle destination; //Field offset: 0x20
		internal int sourceID; //Field offset: 0x30
		internal Vector4 hdrOutputLuminanceParams; //Field offset: 0x34
		internal bool requireSrgbConversion; //Field offset: 0x44
		internal bool enableAlphaOutput; //Field offset: 0x45
		internal BlitMaterialData blitMaterialData; //Field offset: 0x48
		internal UniversalCameraData cameraData; //Field offset: 0x58
		internal bool useFullScreenViewport; //Field offset: 0x60

		public PassData() { }

	}

	private static readonly int s_CameraDepthTextureID; //Field offset: 0x0
	private BlitMaterialData[] m_BlitMaterialData; //Field offset: 0x60

	private static FinalBlitPass() { }

	public FinalBlitPass(RenderPassEvent evt, Material blitMaterial, Material blitHDRMaterial) { }

	public void Dispose() { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData data, RTHandle source, RTHandle destination, UniversalCameraData cameraData, Vector4 scaleBias) { }

	private void InitPassData(UniversalCameraData cameraData, ref PassData passData, BlitType blitType, bool enableAlphaOutput, bool useFullScreenViewport) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, UniversalCameraData cameraData, in TextureHandle src, in TextureHandle dest, TextureHandle overlayUITexture, bool useFullScreenViewport = false) { }

	[Obsolete("Use RTHandles for colorHandle. #from(2022.1) #breakingFrom(2023.1)", True)]
	public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle colorHandle) { }

	public void Setup(RenderTextureDescriptor baseDescriptor, RTHandle colorHandle) { }

	private static void SetupHDROutput(ColorGamut hdrDisplayColorGamut, Material material, Operation hdrOperation, Vector4 hdrOutputParameters, bool rendersOverlayUI) { }

}

