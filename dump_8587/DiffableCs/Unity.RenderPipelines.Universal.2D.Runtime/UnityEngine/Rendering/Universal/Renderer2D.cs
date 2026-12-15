namespace UnityEngine.Rendering.Universal;

internal sealed class Renderer2D : ScriptableRenderer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<ScriptableRenderPass> <>9__63_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OnAfterRendering>b__63_0(ScriptableRenderPass x) { }

	}

	private struct ImportResourceSummary
	{
		internal RenderTargetInfo importInfo; //Field offset: 0x0
		internal RenderTargetInfo importInfoDepth; //Field offset: 0x18
		internal ImportResourceParams cameraColorParams; //Field offset: 0x30
		internal ImportResourceParams cameraDepthParams; //Field offset: 0x4C
		internal ImportResourceParams backBufferColorParams; //Field offset: 0x68
		internal ImportResourceParams backBufferDepthParams; //Field offset: 0x84

	}

	private struct RenderPassInputSummary
	{
		internal bool requiresDepthTexture; //Field offset: 0x0
		internal bool requiresColorTexture; //Field offset: 0x1

	}

	private const int k_FinalBlitPassQueueOffset = 1; //Field offset: 0x0
	private const int k_AfterFinalBlitPassQueueOffset = 2; //Field offset: 0x0
	private static int m_CurrentColorHandle; //Field offset: 0x0
	private static RTHandle m_OffscreenUIColorHandle; //Field offset: 0x8
	internal static bool s_IsLightingActive; //Field offset: 0x10
	internal RTHandle[] m_RenderGraphCameraColorHandles; //Field offset: 0x80
	internal RTHandle m_RenderGraphCameraDepthHandle; //Field offset: 0x88
	private RTHandle m_RenderGraphBackbufferColorHandle; //Field offset: 0x90
	private RTHandle m_RenderGraphBackbufferDepthHandle; //Field offset: 0x98
	private RTHandle m_CameraSortingLayerHandle; //Field offset: 0xA0
	private Material m_BlitMaterial; //Field offset: 0xA8
	private Material m_BlitHDRMaterial; //Field offset: 0xB0
	private Material m_BlitOffscreenUICoverMaterial; //Field offset: 0xB8
	private Material m_SamplingMaterial; //Field offset: 0xC0
	private DrawNormal2DPass m_NormalPass; //Field offset: 0xC8
	private DrawLight2DPass m_LightPass; //Field offset: 0xD0
	private DrawShadow2DPass m_ShadowPass; //Field offset: 0xD8
	private DrawRenderer2DPass m_RendererPass; //Field offset: 0xE0
	private CopyDepthPass m_CopyDepthPass; //Field offset: 0xE8
	private UpscalePass m_UpscalePass; //Field offset: 0xF0
	private CopyCameraSortingLayerPass m_CopyCameraSortingLayerPass; //Field offset: 0xF8
	private CapturePass m_CapturePass; //Field offset: 0x100
	private FinalBlitPass m_FinalBlitPass; //Field offset: 0x108
	private FinalBlitPass m_OffscreenUICoverPrepass; //Field offset: 0x110
	private DrawScreenSpaceUIPass m_DrawOffscreenUIPass; //Field offset: 0x118
	private DrawScreenSpaceUIPass m_DrawOverlayUIPass; //Field offset: 0x120
	private Renderer2DData m_Renderer2DData; //Field offset: 0x128
	private LayerBatch[] m_LayerBatches; //Field offset: 0x130
	private int m_BatchCount; //Field offset: 0x138
	internal bool m_CreateColorTexture; //Field offset: 0x13C
	internal bool m_CreateDepthTexture; //Field offset: 0x13D
	private bool ppcUpscaleRT; //Field offset: 0x13E
	private PostProcessPassRenderGraph m_PostProcessPassRenderGraph; //Field offset: 0x140
	private ColorGradingLutPass m_ColorGradingLutPassRenderGraph; //Field offset: 0x148

	private RTHandle currentRenderGraphCameraColorHandle
	{
		private get { } //Length: 93
	}

	private RTHandle nextRenderGraphCameraColorHandle
	{
		private get { } //Length: 156
	}

	internal static bool supportsMRT
	{
		internal get { } //Length: 22
	}

	internal virtual bool supportsNativeRenderPassRendergraphCompiler
	{
		internal get { } //Length: 3
	}

	public Renderer2D(Renderer2DData data) { }

	private void CleanupRenderGraphResources() { }

	private void CreateCameraDepthCopyTexture(RenderGraph renderGraph, RenderTextureDescriptor descriptor) { }

	private void CreateCameraNormalsTextures(RenderGraph renderGraph, RenderTextureDescriptor descriptor, int width, int height) { }

	private void CreateCameraSortingLayerTexture(RenderGraph renderGraph, RenderTextureDescriptor descriptor) { }

	private void CreateLightTextures(RenderGraph renderGraph, int width, int height) { }

	private void CreateOffscreenUITexture(RenderGraph renderGraph, in RenderTextureDescriptor descriptor) { }

	private void CreateResources(RenderGraph renderGraph) { }

	private void CreateShadowTextures(RenderGraph renderGraph, int width, int height) { }

	protected virtual void Dispose(bool disposing) { }

	private RTHandle get_currentRenderGraphCameraColorHandle() { }

	private RTHandle get_nextRenderGraphCameraColorHandle() { }

	internal static bool get_supportsMRT() { }

	internal virtual bool get_supportsNativeRenderPassRendergraphCompiler() { }

	private ImportResourceSummary GetImportResourceSummary(RenderGraph renderGraph, UniversalCameraData cameraData) { }

	public Renderer2DData GetRenderer2DData() { }

	private RenderPassInputSummary GetRenderPassInputs(UniversalCameraData cameraData) { }

	private void InitializeLayerBatches() { }

	internal static bool IsDepthUsageAllowed(ContextContainer frameData, Renderer2DData rendererData) { }

	internal static bool IsGLESDevice() { }

	private bool IsPixelPerfectCameraEnabled(UniversalCameraData cameraData, out PixelPerfectCamera ppc) { }

	internal static bool IsSceneViewOrPreviewLightingActive(UniversalCameraData cameraData) { }

	private void OnAfterRendering(RenderGraph renderGraph) { }

	private void OnBeforeRendering(RenderGraph renderGraph) { }

	public virtual void OnBeginRenderGraphFrame() { }

	public virtual void OnEndRenderGraphFrame() { }

	internal virtual void OnFinishRenderGraphRendering(CommandBuffer cmd) { }

	private void OnMainRendering(RenderGraph renderGraph) { }

	internal virtual void OnRecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context) { }

	internal void RecordCustomRenderGraphPasses(RenderGraph renderGraph, RenderPassEvent2D activeRPEvent) { }

	private bool RequiresDepthCopyPass(UniversalCameraData cameraData) { }

	public virtual void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData) { }

	public virtual int SupportedCameraStackingTypes() { }

}

