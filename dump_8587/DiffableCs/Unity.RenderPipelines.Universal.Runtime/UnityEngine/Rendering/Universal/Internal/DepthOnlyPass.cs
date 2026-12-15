namespace UnityEngine.Rendering.Universal.Internal;

public class DepthOnlyPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__14_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal RendererListHandle rendererList; //Field offset: 0x10

		public PassData() { }

	}

	private static readonly ShaderTagId k_ShaderTagId; //Field offset: 0x0
	private static readonly int s_CameraDepthTextureID; //Field offset: 0x4
	[CompilerGenerated]
	private ShaderTagId <shaderTagId>k__BackingField; //Field offset: 0x60
	private FilteringSettings m_FilteringSettings; //Field offset: 0x64

	internal ShaderTagId shaderTagId
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	private static DepthOnlyPass() { }

	public DepthOnlyPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private static void ExecutePass(RasterCommandBuffer cmd, RendererList rendererList) { }

	[CompilerGenerated]
	internal ShaderTagId get_shaderTagId() { }

	private RendererListParams InitRendererListParams(UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle depthTexture, uint batchLayerMask, bool setGlobalDepth) { }

	[CompilerGenerated]
	internal void set_shaderTagId(ShaderTagId value) { }

	public void Setup(RenderTextureDescriptor baseDescriptor, RTHandle depthAttachmentHandle) { }

}

