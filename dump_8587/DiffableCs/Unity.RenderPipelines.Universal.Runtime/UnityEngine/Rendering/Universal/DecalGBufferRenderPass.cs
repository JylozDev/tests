namespace UnityEngine.Rendering.Universal;

internal class DecalGBufferRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__11_0(PassData data, RasterGraphContext rgContext) { }

	}

	private class PassData
	{
		internal DecalDrawGBufferSystem drawSystem; //Field offset: 0x10
		internal DecalScreenSpaceSettings settings; //Field offset: 0x18
		internal bool decalLayers; //Field offset: 0x20
		internal UniversalCameraData cameraData; //Field offset: 0x28
		internal RendererListHandle rendererList; //Field offset: 0x30

		public PassData() { }

	}

	private FilteringSettings m_FilteringSettings; //Field offset: 0x60
	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0x80
	private DecalDrawGBufferSystem m_DrawSystem; //Field offset: 0x88
	private DecalScreenSpaceSettings m_Settings; //Field offset: 0x90
	private DeferredLights m_DeferredLights; //Field offset: 0x98
	private bool m_DecalLayers; //Field offset: 0xA0

	public DecalGBufferRenderPass(DecalScreenSpaceSettings settings, DecalDrawGBufferSystem drawSystem, bool decalLayers) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RendererList rendererList) { }

	private void InitPassData(UniversalCameraData cameraData, ref PassData passData) { }

	public virtual void OnCameraCleanup(CommandBuffer cmd) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal void Setup(DeferredLights deferredLights) { }

}

