namespace UnityEngine.Rendering.Universal;

public sealed class UniversalRenderer : ScriptableRenderer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<CopyToDebugTexturePassData, RasterGraphContext> <>9__124_0; //Field offset: 0x8
		public static Predicate<ScriptableRenderPass> <>9__186_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <BlitEmptyTexture>b__124_0(CopyToDebugTexturePassData data, RasterGraphContext context) { }

		internal bool <OnAfterRendering>b__186_0(ScriptableRenderPass x) { }

	}

	[IsReadOnly]
	private struct ClearCameraParams
	{
		internal readonly bool mustClearColor; //Field offset: 0x0
		internal readonly bool mustClearDepth; //Field offset: 0x1
		internal readonly Color clearValue; //Field offset: 0x4

		internal ClearCameraParams(bool clearColor, bool clearDepth, Color clearVal) { }

	}

	private enum ColorCopySchedule : int
	{
		AfterSkybox = 0,
		None = 1,
	}

	private class CopyToDebugTexturePassData
	{
		internal TextureHandle src; //Field offset: 0x10
		internal TextureHandle dest; //Field offset: 0x20

		public CopyToDebugTexturePassData() { }

	}

	private enum DepthCopySchedule : int
	{
		DuringPrepass = 0,
		AfterPrepass = 1,
		AfterGBuffer = 2,
		AfterOpaques = 3,
		AfterSkybox = 4,
		AfterTransparents = 5,
		None = 6,
	}

	private enum OccluderPass : int
	{
		None = 0,
		DepthPrepass = 1,
		ForwardOpaque = 2,
		GBuffer = 3,
	}

	private struct RenderPassInputSummary
	{
		internal bool requiresDepthTexture; //Field offset: 0x0
		internal bool requiresDepthPrepass; //Field offset: 0x1
		internal bool requiresNormalsTexture; //Field offset: 0x2
		internal bool requiresColorTexture; //Field offset: 0x3
		internal bool requiresMotionVectors; //Field offset: 0x4
		internal RenderPassEvent requiresDepthNormalAtEvent; //Field offset: 0x8
		internal RenderPassEvent requiresDepthTextureEarliestEvent; //Field offset: 0xC

	}

	private struct TextureCopySchedules
	{
		internal DepthCopySchedule depth; //Field offset: 0x0
		internal ColorCopySchedule color; //Field offset: 0x4

	}

	private const int k_FinalBlitPassQueueOffset = 1; //Field offset: 0x0
	private const int k_AfterFinalBlitPassQueueOffset = 2; //Field offset: 0x0
	private const string _CameraColorAfterPostProcessingName = "_CameraColorAfterPostProcessing"; //Field offset: 0x0
	private const string _CameraColorUpscaled = "_CameraColorUpscaled"; //Field offset: 0x0
	private const string _CameraDepthAttachmentName = "_CameraDepthAttachment"; //Field offset: 0x0
	private const string _SingleCameraTargetAttachmentName = "_CameraTargetAttachment"; //Field offset: 0x0
	private const string _CameraTargetAttachmentBName = "_CameraTargetAttachmentB"; //Field offset: 0x0
	private const string _CameraTargetAttachmentAName = "_CameraTargetAttachmentA"; //Field offset: 0x0
	private static RTHandle[] m_RenderGraphCameraColorHandles; //Field offset: 0x0
	private static RTHandle m_RenderGraphCameraDepthHandle; //Field offset: 0x8
	private static int m_CurrentColorHandle; //Field offset: 0x10
	private static RTHandle m_RenderGraphDebugTextureHandle; //Field offset: 0x18
	private static RTHandle m_OffscreenUIColorHandle; //Field offset: 0x20
	private static bool m_RequiresIntermediateAttachments; //Field offset: 0x28
	private DepthOnlyPass m_DepthPrepass; //Field offset: 0x80
	private DepthNormalOnlyPass m_DepthNormalPrepass; //Field offset: 0x88
	private MotionVectorRenderPass m_MotionVectorPass; //Field offset: 0x90
	private MainLightShadowCasterPass m_MainLightShadowCasterPass; //Field offset: 0x98
	private AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass; //Field offset: 0xA0
	private GBufferPass m_GBufferPass; //Field offset: 0xA8
	private DeferredPass m_DeferredPass; //Field offset: 0xB0
	private DrawObjectsPass m_RenderOpaqueForwardOnlyPass; //Field offset: 0xB8
	private DrawObjectsPass m_RenderOpaqueForwardPass; //Field offset: 0xC0
	private DrawObjectsWithRenderingLayersPass m_RenderOpaqueForwardWithRenderingLayersPass; //Field offset: 0xC8
	private DrawSkyboxPass m_DrawSkyboxPass; //Field offset: 0xD0
	private CopyDepthPass m_CopyDepthPass; //Field offset: 0xD8
	private CopyColorPass m_CopyColorPass; //Field offset: 0xE0
	private TransparentSettingsPass m_TransparentSettingsPass; //Field offset: 0xE8
	private DrawObjectsPass m_RenderTransparentForwardPass; //Field offset: 0xF0
	private InvokeOnRenderObjectCallbackPass m_OnRenderObjectCallbackPass; //Field offset: 0xF8
	private FinalBlitPass m_FinalBlitPass; //Field offset: 0x100
	private FinalBlitPass m_OffscreenUICoverPrepass; //Field offset: 0x108
	private CapturePass m_CapturePass; //Field offset: 0x110
	private XROcclusionMeshPass m_XROcclusionMeshPass; //Field offset: 0x118
	private CopyDepthPass m_XRCopyDepthPass; //Field offset: 0x120
	private XRDepthMotionPass m_XRDepthMotionPass; //Field offset: 0x128
	private DrawScreenSpaceUIPass m_DrawOffscreenUIPass; //Field offset: 0x130
	private DrawScreenSpaceUIPass m_DrawOverlayUIPass; //Field offset: 0x138
	private CopyColorPass m_HistoryRawColorCopyPass; //Field offset: 0x140
	private CopyDepthPass m_HistoryRawDepthCopyPass; //Field offset: 0x148
	private StencilCrossFadeRenderPass m_StencilCrossFadeRenderPass; //Field offset: 0x150
	private RTHandle m_TargetColorHandle; //Field offset: 0x158
	private RTHandle m_TargetDepthHandle; //Field offset: 0x160
	private ForwardLights m_ForwardLights; //Field offset: 0x168
	private DeferredLights m_DeferredLights; //Field offset: 0x170
	private RenderingMode m_RenderingMode; //Field offset: 0x178
	private DepthPrimingMode m_DepthPrimingMode; //Field offset: 0x17C
	private CopyDepthMode m_CopyDepthMode; //Field offset: 0x180
	private DepthFormat m_CameraDepthAttachmentFormat; //Field offset: 0x184
	private DepthFormat m_CameraDepthTextureFormat; //Field offset: 0x188
	private StencilState m_DefaultStencilState; //Field offset: 0x18C
	private LightCookieManager m_LightCookieManager; //Field offset: 0x198
	private IntermediateTextureMode m_IntermediateTextureMode; //Field offset: 0x1A0
	private Material m_BlitMaterial; //Field offset: 0x1A8
	private Material m_BlitHDRMaterial; //Field offset: 0x1B0
	private Material m_SamplingMaterial; //Field offset: 0x1B8
	private Material m_BlitOffscreenUICoverMaterial; //Field offset: 0x1C0
	private Material m_StencilDeferredMaterial; //Field offset: 0x1C8
	private Material m_ClusterDeferredMaterial; //Field offset: 0x1D0
	private Material m_CameraMotionVecMaterial; //Field offset: 0x1D8
	[CompilerGenerated]
	private LayerMask <prepassLayerMask>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private LayerMask <opaqueLayerMask>k__BackingField; //Field offset: 0x1E4
	[CompilerGenerated]
	private LayerMask <transparentLayerMask>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private bool <shadowTransparentReceive>k__BackingField; //Field offset: 0x1EC
	private Material m_DebugBlitMaterial; //Field offset: 0x1F0
	private bool m_RequiresRenderingLayer; //Field offset: 0x1F8
	private Event m_RenderingLayersEvent; //Field offset: 0x1FC
	private MaskSize m_RenderingLayersMaskSize; //Field offset: 0x200
	private bool m_RenderingLayerProvidesRenderObjectPass; //Field offset: 0x204
	private bool m_RenderingLayerProvidesByDepthNormalPass; //Field offset: 0x205
	private string m_RenderingLayersTextureName; //Field offset: 0x208
	private ColorGradingLutPass m_ColorGradingLutPassRenderGraph; //Field offset: 0x210
	private PostProcessPassRenderGraph m_PostProcessPassRenderGraph; //Field offset: 0x218
	private bool m_IssuedGPUOcclusionUnsupportedMsg; //Field offset: 0x220

	internal bool accurateGbufferNormals
	{
		internal get { } //Length: 25
	}

	internal GraphicsFormat cameraDepthAttachmentFormat
	{
		internal get { } //Length: 90
	}

	internal GraphicsFormat cameraDepthTextureFormat
	{
		internal get { } //Length: 90
	}

	private RTHandle currentRenderGraphCameraColorHandle
	{
		private get { } //Length: 146
	}

	internal DeferredLights deferredLights
	{
		internal get { } //Length: 8
	}

	private bool deferredModeUnsupported
	{
		private get { } //Length: 82
	}

	public DepthPrimingMode depthPrimingMode
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	internal bool isPostProcessPassRenderGraphActive
	{
		internal get { } //Length: 12
	}

	private RTHandle nextRenderGraphCameraColorHandle
	{
		private get { } //Length: 270
	}

	internal LayerMask opaqueLayerMask
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal LayerMask prepassLayerMask
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal RenderingMode renderingModeActual
	{
		internal get { } //Length: 222
	}

	internal RenderingMode renderingModeRequested
	{
		internal get { } //Length: 7
	}

	internal bool shadowTransparentReceive
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public virtual bool supportsGPUOcclusion
	{
		 get { } //Length: 135
	}

	internal virtual bool supportsNativeRenderPassRendergraphCompiler
	{
		internal get { } //Length: 3
	}

	internal LayerMask transparentLayerMask
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal bool usesClusterLightLoop
	{
		internal get { } //Length: 51
	}

	internal bool usesDeferredLighting
	{
		internal get { } //Length: 49
	}

	private static UniversalRenderer() { }

	public UniversalRenderer(UniversalRendererData data) { }

	private static bool AllowPartialDepthNormalsPrepass(bool isDeferred, RenderPassEvent requiresDepthNormalEvent, bool useDepthPriming) { }

	private void BlitEmptyTexture(RenderGraph renderGraph, TextureHandle destination, string passName = "Copy To Debug Texture") { }

	private void BlitToDebugTexture(RenderGraph renderGraph, TextureHandle source, TextureHandle destination, bool isSourceTextureColor = false) { }

	private DepthCopySchedule CalculateDepthCopySchedule(RenderPassEvent earliestDepthReadEvent, bool hasFullPrepass) { }

	private TextureCopySchedules CalculateTextureCopySchedules(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, bool isDeferred, bool requiresDepthPrepass, bool hasFullPrepass, bool requireDepthTexture) { }

	private Rect CalculateUVRect(UniversalCameraData cameraData, int textureHeightPercent) { }

	private Rect CalculateUVRect(UniversalCameraData cameraData, float width, float height) { }

	private static bool CanCopyDepth(UniversalCameraData cameraData) { }

	private void CleanupRenderGraphResources() { }

	private void CopyDepthToDepthTexture(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	private void CorrectForTextureAspectRatio(ref float width, ref float height, float sourceWidth, float sourceHeight) { }

	private void CreateAfterPostProcessTexture(RenderGraph renderGraph, RenderTextureDescriptor descriptor) { }

	private void CreateCameraDepthCopyTexture(RenderGraph renderGraph, TextureDesc descriptor, bool isDepthTexture, Color clearColor) { }

	private void CreateCameraNormalsTexture(RenderGraph renderGraph, TextureDesc descriptor) { }

	private void CreateDebugTexture(RenderTextureDescriptor descriptor) { }

	private void CreateIntermediateCameraColorAttachment(RenderGraph renderGraph, UniversalCameraData cameraData, in TextureDesc cameraDescriptor, bool clearColor, Color clearBackgroundColor) { }

	private void CreateIntermediateCameraDepthAttachment(RenderGraph renderGraph, UniversalCameraData cameraData, in TextureDesc cameraDescriptor, bool clearDepth, Color clearBackgroundDepth, bool depthTextureIsDepthFormat) { }

	private void CreateMotionVectorTextures(RenderGraph renderGraph, TextureDesc descriptor) { }

	private void CreateOffscreenUITexture(RenderGraph renderGraph, TextureDesc descriptor) { }

	private void CreateRenderGraphCameraRenderTargets(RenderGraph renderGraph, bool isCameraTargetOffscreenDepth, bool requireIntermediateAttachments, bool depthTextureIsDepthFormat) { }

	internal static TextureHandle CreateRenderGraphTexture(RenderGraph renderGraph, in RenderTextureDescriptor desc, string name, bool clear, Color color, FilterMode filterMode = 0, TextureWrapMode wrapMode = 1, bool discardOnLastUse = false) { }

	public static TextureHandle CreateRenderGraphTexture(RenderGraph renderGraph, RenderTextureDescriptor desc, string name, bool clear, FilterMode filterMode = 0, TextureWrapMode wrapMode = 1) { }

	internal static TextureHandle CreateRenderGraphTexture(RenderGraph renderGraph, in TextureDesc desc, string name, bool clear, Color clearColor, FilterMode filterMode = 0, TextureWrapMode wrapMode = 1, bool discardOnLastUse = false) { }

	private void CreateRenderingLayersTexture(RenderGraph renderGraph, TextureDesc descriptor) { }

	private bool DebugHandlerRequireDepthPass(UniversalCameraData cameraData) { }

	private void DepthNormalPrepassRender(RenderGraph renderGraph, RenderPassInputSummary renderPassInputs, in TextureHandle depthTarget, uint batchLayerMask, bool setGlobalDepth, bool setGlobalTextures, bool partialPass) { }

	protected virtual void Dispose(bool disposing) { }

	private void ExecuteScheduledDepthCopyWithMotion(RenderGraph renderGraph, UniversalResourceData resourceData, bool renderMotionVectors) { }

	public virtual void FinishRendering(CommandBuffer cmd) { }

	internal bool get_accurateGbufferNormals() { }

	internal GraphicsFormat get_cameraDepthAttachmentFormat() { }

	internal GraphicsFormat get_cameraDepthTextureFormat() { }

	private RTHandle get_currentRenderGraphCameraColorHandle() { }

	internal DeferredLights get_deferredLights() { }

	private bool get_deferredModeUnsupported() { }

	public DepthPrimingMode get_depthPrimingMode() { }

	internal bool get_isPostProcessPassRenderGraphActive() { }

	private RTHandle get_nextRenderGraphCameraColorHandle() { }

	[CompilerGenerated]
	internal LayerMask get_opaqueLayerMask() { }

	[CompilerGenerated]
	internal LayerMask get_prepassLayerMask() { }

	internal RenderingMode get_renderingModeActual() { }

	internal RenderingMode get_renderingModeRequested() { }

	[CompilerGenerated]
	internal bool get_shadowTransparentReceive() { }

	public virtual bool get_supportsGPUOcclusion() { }

	internal virtual bool get_supportsNativeRenderPassRendergraphCompiler() { }

	[CompilerGenerated]
	internal LayerMask get_transparentLayerMask() { }

	internal bool get_usesClusterLightLoop() { }

	internal bool get_usesDeferredLighting() { }

	private ClearCameraParams GetClearCameraParams(UniversalCameraData cameraData) { }

	private static RenderPassInputSummary GetRenderPassInputs(bool isTemporalAAEnabled, bool postProcessingEnabled, bool isSceneViewCamera, bool renderingLayerProvidesByDepthNormalPass, List<ScriptableRenderPass> activeRenderPassQueue, MotionVectorRenderPass motionVectorPass) { }

	internal static void GetTextureDesc(in RenderTextureDescriptor desc, out TextureDesc rgDesc) { }

	private static bool HasActiveRenderFeatures(List<ScriptableRendererFeature> rendererFeatures) { }

	private static bool HasPassesRequiringIntermediateTexture(List<ScriptableRenderPass> activeRenderPassQueue) { }

	private void ImportBackBuffers(RenderGraph renderGraph, UniversalCameraData cameraData, Color clearBackgroundColor, bool isCameraTargetOffscreenDepth) { }

	private void InstanceOcclusionTest(RenderGraph renderGraph, UniversalCameraData cameraData, OcclusionTest occlusionTest) { }

	private static bool IsDepthPrimingEnabledRenderGraph(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, DepthPrimingMode depthPrimingMode, bool requireDepthTexture, bool requirePrepassForTextures, bool usesDeferredLighting) { }

	private static bool IsGLDevice() { }

	private static bool IsGLESDevice() { }

	public static bool IsOffscreenDepthTexture(UniversalCameraData cameraData) { }

	public static bool IsOffscreenDepthTexture(ref CameraData cameraData) { }

	private static bool IsScalableBufferManagerUsed(UniversalCameraData cameraData) { }

	private static bool IsWebGL() { }

	private void OnAfterRendering(RenderGraph renderGraph, bool applyPostProcessing) { }

	private void OnBeforeRendering(RenderGraph renderGraph) { }

	public virtual void OnBeginRenderGraphFrame() { }

	public virtual void OnEndRenderGraphFrame() { }

	internal virtual void OnFinishRenderGraphRendering(CommandBuffer cmd) { }

	private void OnMainRendering(RenderGraph renderGraph, ScriptableRenderContext context, in RenderPassInputSummary renderPassInputs, bool requiresPrepass, bool requireDepthTexture) { }

	private void OnOffscreenDepthTextureRendering(RenderGraph renderGraph, ScriptableRenderContext context, UniversalResourceData resourceData, UniversalCameraData cameraData) { }

	internal virtual void OnRecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context) { }

	internal static bool PlatformRequiresExplicitMsaaResolve() { }

	private void RecordCustomPassesWithDepthCopyAndMotion(RenderGraph renderGraph, UniversalResourceData resourceData, RenderPassEvent earliestDepthReadEvent, RenderPassEvent currentEvent, bool renderMotionVectors) { }

	internal virtual void ReleaseRenderTargets() { }

	private void RenderMotionVectors(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	private void RenderRawColorDepthHistory(RenderGraph renderGraph, UniversalCameraData cameraData, UniversalResourceData resourceData) { }

	private static bool RequireDepthTexture(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, bool applyPostProcessing) { }

	private bool RequirePrepassForTextures(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, bool requireDepthTexture) { }

	private bool RequiresIntermediateAttachments(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, bool requireCopyFromDepth, bool applyPostProcessing) { }

	private static bool RequiresIntermediateColorTexture(UniversalCameraData cameraData, in RenderPassInputSummary renderPassInputs, bool usesDeferredLighting, bool applyPostProcessing) { }

	public void set_depthPrimingMode(DepthPrimingMode value) { }

	[CompilerGenerated]
	internal void set_opaqueLayerMask(LayerMask value) { }

	[CompilerGenerated]
	internal void set_prepassLayerMask(LayerMask value) { }

	[CompilerGenerated]
	internal void set_shadowTransparentReceive(bool value) { }

	[CompilerGenerated]
	internal void set_transparentLayerMask(LayerMask value) { }

	internal void SetRenderingLayersGlobalTextures(RenderGraph renderGraph) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void Setup(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private void SetupAfterPostRenderGraphFinalPassDebug(RenderGraph renderGraph, ContextContainer frameData) { }

	public virtual void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private void SetupRenderGraphFinalPassDebug(RenderGraph renderGraph, ContextContainer frameData) { }

	internal void SetupRenderGraphLights(RenderGraph renderGraph, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	private void SetupRenderingLayers(int msaaSamples) { }

	private void SetupTargetHandles(UniversalCameraData cameraData) { }

	private static void SetupVFXCameraBuffer(UniversalCameraData cameraData) { }

	public virtual int SupportedCameraStackingTypes() { }

	protected private virtual bool SupportsCameraNormals() { }

	protected private virtual bool SupportsCameraOpaque() { }

	protected private virtual bool SupportsMotionVectors() { }

	private void UpdateCameraHistory(UniversalCameraData cameraData) { }

	private void UpdateInstanceOccluders(RenderGraph renderGraph, UniversalCameraData cameraData, TextureHandle depthTexture) { }

}

