namespace UnityEngine.Rendering.Universal;

internal class DrawScreenSpaceUIPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__13_0; //Field offset: 0x8
		public static BaseRenderFunc<UnsafePassData, UnsafeGraphContext> <>9__13_1; //Field offset: 0x10
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__14_0; //Field offset: 0x18
		public static BaseRenderFunc<UnsafePassData, UnsafeGraphContext> <>9__14_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <RenderOffscreen>b__13_0(PassData data, RasterGraphContext context) { }

		internal void <RenderOffscreen>b__13_1(UnsafePassData data, UnsafeGraphContext context) { }

		internal void <RenderOverlay>b__14_0(PassData data, RasterGraphContext context) { }

		internal void <RenderOverlay>b__14_1(UnsafePassData data, UnsafeGraphContext context) { }

	}

	private class PassData
	{
		internal RendererListHandle rendererList; //Field offset: 0x10

		public PassData() { }

	}

	private class UnsafePassData
	{
		internal RendererListHandle rendererList; //Field offset: 0x10
		internal TextureHandle colorTarget; //Field offset: 0x1C

		public UnsafePassData() { }

	}

	private RTHandle m_ColorTarget; //Field offset: 0x60
	private RTHandle m_DepthTarget; //Field offset: 0x68
	private bool m_RenderOffscreen; //Field offset: 0x70

	public DrawScreenSpaceUIPass(RenderPassEvent evt, bool renderOffscreen) { }

	private static void ConfigureColorDescriptor(ref RenderTextureDescriptor descriptor, int cameraWidth, int cameraHeight) { }

	private static void ConfigureDepthDescriptor(ref RenderTextureDescriptor descriptor, GraphicsFormat depthStencilFormat, int targetWidth, int targetHeight) { }

	internal static void ConfigureOffscreenUITextureDesc(ref TextureDesc textureDesc) { }

	public void Dispose() { }

	private static void ExecutePass(RasterCommandBuffer commandBuffer, PassData passData, RendererList rendererList) { }

	private static void ExecutePass(UnsafeCommandBuffer commandBuffer, UnsafePassData passData, RendererList rendererList) { }

	internal void RenderOffscreen(RenderGraph renderGraph, ContextContainer frameData, GraphicsFormat depthStencilFormat, TextureHandle overlayUITexture) { }

	internal void RenderOverlay(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle colorBuffer, in TextureHandle depthBuffer) { }

	public void Setup(UniversalCameraData cameraData, GraphicsFormat depthStencilFormat) { }

}

