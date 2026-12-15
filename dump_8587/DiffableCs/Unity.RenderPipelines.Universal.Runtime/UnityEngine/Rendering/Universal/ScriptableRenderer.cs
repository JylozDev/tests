namespace UnityEngine.Rendering.Universal;

public abstract class ScriptableRenderer : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__98_0; //Field offset: 0x8
		public static BaseRenderFunc<VFXProcessCameraPassData, UnsafeGraphContext> <>9__100_0; //Field offset: 0x10
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__101_0; //Field offset: 0x18
		public static BaseRenderFunc<BeginXRPassData, RasterGraphContext> <>9__107_0; //Field offset: 0x20
		public static BaseRenderFunc<EndXRPassData, RasterGraphContext> <>9__109_0; //Field offset: 0x28
		public static BaseRenderFunc<DummyData, UnsafeGraphContext> <>9__111_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <BeginRenderGraphXRRendering>b__107_0(BeginXRPassData data, RasterGraphContext context) { }

		internal void <EndRenderGraphXRRendering>b__109_0(EndXRPassData data, RasterGraphContext context) { }

		internal void <InitRenderGraphFrame>b__98_0(PassData data, UnsafeGraphContext rgContext) { }

		internal void <ProcessVFXCameraCommand>b__100_0(VFXProcessCameraPassData data, UnsafeGraphContext context) { }

		internal void <SetEditorTarget>b__111_0(DummyData data, UnsafeGraphContext context) { }

		internal void <SetupRenderGraphCameraProperties>b__101_0(PassData data, RasterGraphContext context) { }

	}

	private class BeginXRPassData
	{
		internal UniversalCameraData cameraData; //Field offset: 0x10

		public BeginXRPassData() { }

	}

	private class DrawGizmosPassData
	{
		public RendererListHandle gizmoRenderList; //Field offset: 0x10
		public TextureHandle color; //Field offset: 0x1C
		public TextureHandle depth; //Field offset: 0x2C

		public DrawGizmosPassData() { }

	}

	private class DrawWireOverlayPassData
	{
		public RendererListHandle wireOverlayList; //Field offset: 0x10

		public DrawWireOverlayPassData() { }

	}

	private class DummyData
	{

		public DummyData() { }

	}

	private class EndXRPassData
	{
		public UniversalCameraData cameraData; //Field offset: 0x10

		public EndXRPassData() { }

	}

	private class PassData
	{
		internal ScriptableRenderer renderer; //Field offset: 0x10
		internal UniversalCameraData cameraData; //Field offset: 0x18
		internal TextureHandle target; //Field offset: 0x20
		internal Vector2Int cameraTargetSizeCopy; //Field offset: 0x30

		public PassData() { }

	}

	private static class Profiling
	{
		private const string k_Name = "ScriptableRenderer"; //Field offset: 0x0
		public static readonly ProfilingSampler setPerCameraShaderVariables; //Field offset: 0x0
		public static readonly ProfilingSampler sortRenderPasses; //Field offset: 0x8
		public static readonly ProfilingSampler recordRenderGraph; //Field offset: 0x10
		public static readonly ProfilingSampler setupCamera; //Field offset: 0x18
		public static readonly ProfilingSampler vfxProcessCamera; //Field offset: 0x20
		public static readonly ProfilingSampler addRenderPasses; //Field offset: 0x28
		public static readonly ProfilingSampler clearRenderingState; //Field offset: 0x30
		public static readonly ProfilingSampler internalFinishRenderingCommon; //Field offset: 0x38
		public static readonly ProfilingSampler drawGizmos; //Field offset: 0x40
		public static readonly ProfilingSampler drawWireOverlay; //Field offset: 0x48
		internal static readonly ProfilingSampler beginXRRendering; //Field offset: 0x50
		internal static readonly ProfilingSampler endXRRendering; //Field offset: 0x58
		internal static readonly ProfilingSampler initRenderGraphFrame; //Field offset: 0x60
		internal static readonly ProfilingSampler setEditorTarget; //Field offset: 0x68

		private static Profiling() { }

	}

	public struct RenderBlocks : IDisposable
	{
		internal struct BlockRange : IDisposable
		{
			private int m_Current; //Field offset: 0x0
			private int m_End; //Field offset: 0x4

			public int Current
			{
				 get { } //Length: 3
			}

			public BlockRange(int begin, int end) { }

			public override void Dispose() { }

			public int get_Current() { }

			public BlockRange GetEnumerator() { }

			public bool MoveNext() { }

		}

		private NativeArray<RenderPassEvent> m_BlockEventLimits; //Field offset: 0x0
		private NativeArray<Int32> m_BlockRanges; //Field offset: 0x10
		private NativeArray<Int32> m_BlockRangeLengths; //Field offset: 0x20

		public RenderBlocks(List<ScriptableRenderPass> activeRenderPassQueue) { }

		public override void Dispose() { }

		private void FillBlockRanges(List<ScriptableRenderPass> activeRenderPassQueue) { }

		public int GetLength(int index) { }

		public BlockRange GetRange(int index) { }

	}

	internal class RenderingFeatures
	{
		[CompilerGenerated]
		private bool <cameraStacking>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private bool <msaa>k__BackingField; //Field offset: 0x11

		[Obsolete("cameraStacking has been deprecated use SupportedCameraRenderTypes() in ScriptableRenderer instead. #from(2022.2) #breakingFrom(2023.1)", True)]
		public bool cameraStacking
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public bool msaa
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public RenderingFeatures() { }

		[CompilerGenerated]
		public bool get_cameraStacking() { }

		[CompilerGenerated]
		public bool get_msaa() { }

		[CompilerGenerated]
		public void set_cameraStacking(bool value) { }

		[CompilerGenerated]
		public void set_msaa(bool value) { }

	}

	private static class RenderPassBlock
	{
		public static readonly int BeforeRendering; //Field offset: 0x0
		public static readonly int MainRenderingOpaque; //Field offset: 0x4
		public static readonly int MainRenderingTransparent; //Field offset: 0x8
		public static readonly int AfterRendering; //Field offset: 0xC

		private static RenderPassBlock() { }

	}

	private class VFXProcessCameraPassData
	{
		internal UniversalRenderingData renderingData; //Field offset: 0x10
		internal Camera camera; //Field offset: 0x18
		internal VFXCameraXRSettings cameraXRSettings; //Field offset: 0x20
		internal XRPass xrPass; //Field offset: 0x30

		public VFXProcessCameraPassData() { }

	}

	internal static ScriptableRenderer current; //Field offset: 0x0
	private const int k_RenderPassBlockCount = 4; //Field offset: 0x0
	private static bool m_UseOptimizedStoreActions; //Field offset: 0x8
	protected static readonly RTHandle k_CameraTarget; //Field offset: 0x10
	private static RenderTargetIdentifier[] m_ActiveColorAttachmentIDs; //Field offset: 0x18
	private static RTHandle[] m_ActiveColorAttachments; //Field offset: 0x20
	private static RTHandle m_ActiveDepthAttachment; //Field offset: 0x28
	private static RenderBufferStoreAction[] m_ActiveColorStoreActions; //Field offset: 0x30
	private static RenderBufferStoreAction m_ActiveDepthStoreAction; //Field offset: 0x38
	private static RenderTargetIdentifier[][] m_TrimmedColorAttachmentCopyIDs; //Field offset: 0x40
	private static RTHandle[][] m_TrimmedColorAttachmentCopies; //Field offset: 0x48
	private static Plane[] s_Planes; //Field offset: 0x50
	private static Vector4[] s_VectorPlanes; //Field offset: 0x58
	[CompilerGenerated]
	private ProfilingSampler <profilingExecute>k__BackingField; //Field offset: 0x10
	internal bool hasReleasedRTs; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DebugHandler <DebugHandler>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private RenderingFeatures <supportedRenderingFeatures>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private GraphicsDeviceType[] <unsupportedGraphicsDeviceTypes>k__BackingField; //Field offset: 0x30
	private StoreActionsOptimization m_StoreActionsOptimizationSetting; //Field offset: 0x38
	private List<ScriptableRenderPass> m_ActiveRenderPassQueue; //Field offset: 0x40
	private List<ScriptableRendererFeature> m_RendererFeatures; //Field offset: 0x48
	private RTHandle m_CameraColorTarget; //Field offset: 0x50
	private RTHandle m_CameraDepthTarget; //Field offset: 0x58
	private RTHandle m_CameraResolveTarget; //Field offset: 0x60
	private bool m_FirstTimeCameraColorTargetIsBound; //Field offset: 0x68
	private bool m_FirstTimeCameraDepthTargetIsBound; //Field offset: 0x69
	private bool m_IsPipelineExecuting; //Field offset: 0x6A
	internal bool useRenderPassEnabled; //Field offset: 0x6B
	private ContextContainer m_frameData; //Field offset: 0x70
	[CompilerGenerated]
	private bool <useDepthPriming>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private bool <stripShadowsOffVariants>k__BackingField; //Field offset: 0x79
	[CompilerGenerated]
	private bool <stripAdditionalLightOffVariants>k__BackingField; //Field offset: 0x7A

	protected List<ScriptableRenderPass> activeRenderPassQueue
	{
		 get { } //Length: 5
	}

	[Obsolete("Use cameraColorTargetHandle. #from(2022.1) #breakingFrom(2023.2)", True)]
	public RenderTargetIdentifier cameraColorTarget
	{
		 get { } //Length: 78
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public RTHandle cameraColorTargetHandle
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("cameraDepth has been renamed to cameraDepthTarget. #from(2021.1) #breakingFrom(2023.1) (UnityUpgradable) -> cameraDepthTarget", True)]
	public RenderTargetIdentifier cameraDepth
	{
		 get { } //Length: 51
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public RTHandle cameraDepthTargetHandle
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	internal DebugHandler DebugHandler
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal ContextContainer frameData
	{
		internal get { } //Length: 5
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	protected ProfilingSampler profilingExecute
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected List<ScriptableRendererFeature> rendererFeatures
	{
		 get { } //Length: 5
	}

	internal bool stripAdditionalLightOffVariants
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal bool stripShadowsOffVariants
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public RenderingFeatures supportedRenderingFeatures
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override bool supportsGPUOcclusion
	{
		 get { } //Length: 3
	}

	internal override bool supportsNativeRenderPassRendergraphCompiler
	{
		internal get { } //Length: 3
	}

	public GraphicsDeviceType[] unsupportedGraphicsDeviceTypes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal bool useDepthPriming
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	private static ScriptableRenderer() { }

	public ScriptableRenderer(ScriptableRendererData data) { }

	internal void AddRenderPasses(ref RenderingData renderingData) { }

	 int AdjustAndGetScreenMSAASamples(RenderGraph renderGraph, bool useIntermediateColorTarget) { }

	internal void BeginRenderGraphXRRendering(RenderGraph renderGraph) { }

	private static void CalculateBillboardProperties(in Matrix4x4 worldToCameraMatrix, out Vector3 billboardTangent, out Vector3 billboardNormal, out float cameraXZAngle) { }

	internal void CalculateSplitEventRange(RenderPassEvent startInjectionPoint, RenderPassEvent targetEvent, out RenderPassEvent startEvent, out RenderPassEvent splitEvent, out RenderPassEvent endEvent) { }

	internal void Clear(CameraRenderType cameraType) { }

	private static void ClearRenderingState(IBaseCommandBuffer cmd) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureCameraTarget(RTHandle colorTarget, RTHandle depthTarget) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	internal void DrawRenderGraphGizmos(RenderGraph renderGraph, ContextContainer frameData, TextureHandle color, TextureHandle depth, GizmoSubset gizmoSubset) { }

	internal void DrawRenderGraphWireOverlay(RenderGraph renderGraph, ContextContainer frameData, TextureHandle color) { }

	internal override void EnableSwapBufferMSAA(bool enable) { }

	internal void EndRenderGraphXRRendering(RenderGraph renderGraph) { }

	public void EnqueuePass(ScriptableRenderPass pass) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	internal void FinishRenderGraphRendering(CommandBuffer cmd) { }

	public override void FinishRendering(CommandBuffer cmd) { }

	protected List<ScriptableRenderPass> get_activeRenderPassQueue() { }

	public RenderTargetIdentifier get_cameraColorTarget() { }

	public RTHandle get_cameraColorTargetHandle() { }

	public RenderTargetIdentifier get_cameraDepth() { }

	public RTHandle get_cameraDepthTargetHandle() { }

	[CompilerGenerated]
	internal DebugHandler get_DebugHandler() { }

	internal ContextContainer get_frameData() { }

	[CompilerGenerated]
	protected ProfilingSampler get_profilingExecute() { }

	protected List<ScriptableRendererFeature> get_rendererFeatures() { }

	[CompilerGenerated]
	internal bool get_stripAdditionalLightOffVariants() { }

	[CompilerGenerated]
	internal bool get_stripShadowsOffVariants() { }

	[CompilerGenerated]
	public RenderingFeatures get_supportedRenderingFeatures() { }

	public override bool get_supportsGPUOcclusion() { }

	internal override bool get_supportsNativeRenderPassRendergraphCompiler() { }

	[CompilerGenerated]
	public GraphicsDeviceType[] get_unsupportedGraphicsDeviceTypes() { }

	[CompilerGenerated]
	internal bool get_useDepthPriming() { }

	protected static ClearFlag GetCameraClearFlag(ref CameraData cameraData) { }

	protected static ClearFlag GetCameraClearFlag(UniversalCameraData cameraData) { }

	private void InitRenderGraphFrame(RenderGraph renderGraph) { }

	private void InternalFinishRenderingCommon(CommandBuffer cmd, bool resolveFinalTarget) { }

	internal bool IsSceneFilteringEnabled(Camera camera) { }

	public override void OnBeginRenderGraphFrame() { }

	public override void OnEndRenderGraphFrame() { }

	internal override void OnFinishRenderGraphRendering(CommandBuffer cmd) { }

	internal void OnPreCullRenderPasses(in CameraData cameraData) { }

	internal override void OnRecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context) { }

	internal void ProcessVFXCameraCommand(RenderGraph renderGraph) { }

	internal void RecordCustomRenderGraphPasses(RenderGraph renderGraph, RenderPassEvent injectionPoint) { }

	internal void RecordCustomRenderGraphPasses(RenderGraph renderGraph, RenderPassEvent startInjectionPoint, RenderPassEvent endInjectionPoint) { }

	internal void RecordCustomRenderGraphPassesInEventRange(RenderGraph renderGraph, RenderPassEvent eventStart, RenderPassEvent eventEnd) { }

	internal void RecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context) { }

	internal override void ReleaseRenderTargets() { }

	public void set_cameraColorTargetHandle(RTHandle value) { }

	public void set_cameraDepthTargetHandle(RTHandle value) { }

	[CompilerGenerated]
	protected void set_profilingExecute(ProfilingSampler value) { }

	[CompilerGenerated]
	internal void set_stripAdditionalLightOffVariants(bool value) { }

	[CompilerGenerated]
	internal void set_stripShadowsOffVariants(bool value) { }

	[CompilerGenerated]
	public void set_supportedRenderingFeatures(RenderingFeatures value) { }

	[CompilerGenerated]
	public void set_unsupportedGraphicsDeviceTypes(GraphicsDeviceType[] value) { }

	[CompilerGenerated]
	internal void set_useDepthPriming(bool value) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public static void SetCameraMatrices(CommandBuffer cmd, ref CameraData cameraData, bool setInverseMatrices) { }

	internal static void SetCameraMatrices(RasterCommandBuffer cmd, UniversalCameraData cameraData, bool setInverseMatrices, bool isTargetFlipped) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public static void SetCameraMatrices(CommandBuffer cmd, UniversalCameraData cameraData, bool setInverseMatrices) { }

	private void SetEditorTarget(RenderGraph renderGraph) { }

	private void SetPerCameraBillboardProperties(RasterCommandBuffer cmd, UniversalCameraData cameraData) { }

	private void SetPerCameraClippingPlaneProperties(RasterCommandBuffer cmd, in UniversalCameraData cameraData, bool isTargetFlipped) { }

	private void SetPerCameraShaderVariables(RasterCommandBuffer cmd, UniversalCameraData cameraData, Vector2Int cameraTargetSizeCopy, bool isTargetFlipped) { }

	private static void SetShaderTimeValues(IBaseCommandBuffer cmd, float time, float deltaTime, float smoothDeltaTime) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData) { }

	public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public override void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData) { }

	internal void SetupRenderGraphCameraProperties(RenderGraph renderGraph, TextureHandle target) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	protected void SetupRenderPasses(in RenderingData renderingData) { }

	internal static void SortStable(List<ScriptableRenderPass> list) { }

	public override int SupportedCameraStackingTypes() { }

	protected private override bool SupportsCameraNormals() { }

	protected private override bool SupportsCameraOpaque() { }

	public bool SupportsCameraStackingType(CameraRenderType cameraRenderType) { }

	protected private override bool SupportsMotionVectors() { }

	internal override void SwapColorBuffer(CommandBuffer cmd) { }

}

