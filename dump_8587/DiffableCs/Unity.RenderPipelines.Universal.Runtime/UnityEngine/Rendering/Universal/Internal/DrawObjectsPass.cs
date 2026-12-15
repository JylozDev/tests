namespace UnityEngine.Rendering.Universal.Internal;

public class DrawObjectsPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__19_0(PassData data, RasterGraphContext context) { }

	}

	public class PassData
	{
		internal TextureHandle albedoHdl; //Field offset: 0x10
		internal TextureHandle depthHdl; //Field offset: 0x20
		internal TextureHandle screenSpaceIrradianceHdl; //Field offset: 0x30
		internal UniversalCameraData cameraData; //Field offset: 0x40
		internal bool isOpaque; //Field offset: 0x48
		internal bool shouldTransparentsReceiveShadows; //Field offset: 0x49
		internal uint batchLayerMask; //Field offset: 0x4C
		internal bool isActiveTargetBackBuffer; //Field offset: 0x50
		internal RendererListHandle rendererListHdl; //Field offset: 0x54
		internal RendererListHandle objectsWithErrorRendererListHdl; //Field offset: 0x60
		internal DebugRendererLists debugRendererLists; //Field offset: 0x70
		internal RendererList rendererList; //Field offset: 0x78
		internal RendererList objectsWithErrorRendererList; //Field offset: 0x90

		public PassData() { }

	}

	private static readonly int s_DrawObjectPassDataPropID; //Field offset: 0x0
	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public bool m_IsActiveTargetBackBuffer; //Field offset: 0x60
	private FilteringSettings m_FilteringSettings; //Field offset: 0x64
	private RenderStateBlock m_RenderStateBlock; //Field offset: 0x84
	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0xF0
	private bool m_IsOpaque; //Field offset: 0xF8
	public bool m_ShouldTransparentsReceiveShadows; //Field offset: 0xF9

	private static DrawObjectsPass() { }

	public DrawObjectsPass(string profilerTag, ShaderTagId[] shaderTagIds, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	public DrawObjectsPass(string profilerTag, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	internal DrawObjectsPass(URPProfileId profileId, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	internal static bool CanDisableZWrite(UniversalCameraData cameraData, bool isOpaque) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	internal static void ExecutePass(RasterCommandBuffer cmd, PassData data, RendererList rendererList, RendererList objectsWithErrorRendererList, bool yFlip) { }

	internal void Init(bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference, ShaderTagId[] shaderTagIds = null) { }

	internal void InitPassData(UniversalCameraData cameraData, ref PassData passData, uint batchLayerMask, bool isActiveTargetBackBuffer = false) { }

	internal void InitRendererLists(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, ref PassData passData, ScriptableRenderContext context, RenderGraph renderGraph, bool useRenderGraph, bool zWriteOff) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, TextureHandle colorTarget, TextureHandle depthTarget, TextureHandle mainShadowsTexture, TextureHandle additionalShadowsTexture, uint batchLayerMask = 4294967295, bool isMainOpaquePass = false) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void Setup(RTHandle colorAttachment, RTHandle renderingLayersTexture, RTHandle depthAttachment) { }

}

