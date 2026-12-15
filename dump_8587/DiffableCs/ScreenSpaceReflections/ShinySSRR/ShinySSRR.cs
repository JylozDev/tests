namespace ShinySSRR;

public class ShinySSRR : ScriptableRendererFeature
{
	internal class DepthRenderPass : ScriptableRenderPass
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__14_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal void <RecordRenderGraph>b__14_0(PassData passData, UnsafeGraphContext context) { }

		}

		private class PassData
		{
			public RendererListHandle rendererListHandle; //Field offset: 0x10
			public UniversalCameraData cameraData; //Field offset: 0x20

			public PassData() { }

		}

		private static class ShaderParams
		{
			public const string CustomDepthTextureName = "_SSRCustomDepthTexture"; //Field offset: 0x0
			public static int CustomDepthTexture; //Field offset: 0x0
			public const string SKW_DEPTH_PREPASS = "SSR_DEPTH_PREPASS"; //Field offset: 0x0
			public static int CustomDepthAlphaCutoff; //Field offset: 0x4
			public static int CustomDepthBaseMap; //Field offset: 0x8

			private static ShaderParams() { }

		}

		private const string m_ProfilerTag = "SSR Custom Depth PrePass"; //Field offset: 0x0
		private const string m_DepthOnlyShader = "Hidden/Kronnect/SSR/DepthOnly"; //Field offset: 0x0
		public static int transparentLayerMask; //Field offset: 0x0
		private const bool useOptimizedDepthOnlyShader = True; //Field offset: 0x0
		private static FilteringSettings filterSettings; //Field offset: 0x4
		private static readonly List<ShaderTagId> shaderTagIdList; //Field offset: 0x28
		private static Material depthOnlyMaterial; //Field offset: 0x30
		private RTHandle m_Depth; //Field offset: 0x60

		private static DepthRenderPass() { }

		public DepthRenderPass() { }

		public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

		public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

		public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

		public void Setup(int transparentLayerMask) { }

	}

	internal class SmoothnessMetallicPass : ScriptableRenderPass
	{
		private class PassData
		{
			public RendererListHandle rendererListHandle; //Field offset: 0x10
			public UniversalCameraData cameraData; //Field offset: 0x20

			public PassData() { }

		}

		private static class ShaderParams
		{
			public const string SmoothnessMetallicRTName = "_SmoothnessMetallicRT"; //Field offset: 0x0
			public static int SmoothnessMetallicRT; //Field offset: 0x0

			private static ShaderParams() { }

		}

		private const string m_ProfilerTag = "Shiny SSR Smoothness Metallic Pass"; //Field offset: 0x0
		private FilteringSettings filterSettings; //Field offset: 0x60
		private readonly List<ShaderTagId> shaderTagIdList; //Field offset: 0x80
		private RTHandle smootnessMetallicRT; //Field offset: 0x88

		public SmoothnessMetallicPass() { }

		[CompilerGenerated]
		private void <RecordRenderGraph>b__9_0(PassData passData, UnsafeGraphContext context) { }

		public void CleanUp() { }

		public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

		public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

		public virtual void FrameCleanup(CommandBuffer cmd) { }

		public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	}

	private class SSRBackfacesPass : ScriptableRenderPass
	{
		private class PassData
		{
			public RendererListHandle rendererListHandle; //Field offset: 0x10
			public RenderTextureDescriptor sourceDesc; //Field offset: 0x1C

			public PassData() { }

		}

		private const string m_ProfilerTag = "Shiny SSR Backfaces Pass"; //Field offset: 0x0
		private const string m_DepthOnlyShader = "Hidden/Kronnect/SSR/DepthOnly"; //Field offset: 0x0
		private static readonly int _Cull; //Field offset: 0x0
		private static FilteringSettings filterSettings; //Field offset: 0x4
		private static readonly List<ShaderTagId> shaderTagIdList; //Field offset: 0x28
		private Material depthOnlyMaterial; //Field offset: 0x60
		private RTHandle m_Depth; //Field offset: 0x68
		private ShinyScreenSpaceRaytracedReflections settings; //Field offset: 0x70

		private static SSRBackfacesPass() { }

		public SSRBackfacesPass() { }

		[CompilerGenerated]
		private void <RecordRenderGraph>b__13_0(PassData passData, UnsafeGraphContext context) { }

		public void CleanUp() { }

		public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

		public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

		public virtual void FrameCleanup(CommandBuffer cmd) { }

		public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

		public void Setup(ShinyScreenSpaceRaytracedReflections settings) { }

	}

	internal class SSRPass : ScriptableRenderPass
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__23_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal void <RecordRenderGraph>b__23_0(PassData passData, UnsafeGraphContext context) { }

		}

		private class PassData
		{
			public CommandBuffer cmd; //Field offset: 0x10
			public Camera cam; //Field offset: 0x18
			public RenderTextureDescriptor sourceDesc; //Field offset: 0x20
			public RTHandle source; //Field offset: 0x58
			public TextureHandle colorTexture; //Field offset: 0x60
			public TextureHandle depthTexture; //Field offset: 0x70
			public TextureHandle cameraNormalsTexture; //Field offset: 0x80
			public TextureHandle motionVectorTexture; //Field offset: 0x90
			public TextureHandle gBuffer0; //Field offset: 0xA0
			public TextureHandle gBuffer1; //Field offset: 0xB0
			public TextureHandle gBuffer2; //Field offset: 0xC0
			public RendererListHandle doubleRenderersRendererListHandle; //Field offset: 0xD0

			public PassData() { }

		}

		private const string SHINY_CBUFNAME = "Shiny SSR"; //Field offset: 0x0
		private const float GOLDEN_RATIO = 0,618034; //Field offset: 0x0
		private const int MIP_COUNT = 5; //Field offset: 0x0
		private static Material mat; //Field offset: 0x0
		private static Material matExclude; //Field offset: 0x8
		public static ShinyScreenSpaceRaytracedReflections settings; //Field offset: 0x10
		private static ShinySSRR ssrFeature; //Field offset: 0x18
		private static readonly Plane[] frustumPlanes; //Field offset: 0x20
		private static Int32[] rtPyramid; //Field offset: 0x28
		private static readonly Dictionary<Camera, RenderTexture> prevs; //Field offset: 0x30
		private static Mesh _fullScreenMesh; //Field offset: 0x38
		private ScriptableRenderer renderer; //Field offset: 0x60
		private Texture noiseTex; //Field offset: 0x68
		private Texture2D metallicGradientTex; //Field offset: 0x70
		private Texture2D smoothnessGradientTex; //Field offset: 0x78
		private readonly PassData passData; //Field offset: 0x80
		private Color[] colors; //Field offset: 0x88

		public static Mesh fullscreenMesh
		{
			 get { } //Length: 1354
		}

		private static SSRPass() { }

		public SSRPass() { }

		public void CleanUp() { }

		private static void ComputeDepth(CommandBuffer cmd, RenderTextureDescriptor desc, Camera cam) { }

		public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

		public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

		private static void ExecuteInternal(PassData passData) { }

		public virtual void FrameCleanup(CommandBuffer cmd) { }

		private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier destination, Pass pass) { }

		private static void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Pass pass) { }

		public static Mesh get_fullscreenMesh() { }

		private ScriptableRenderPassInput GetRequiredInputs() { }

		public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

		public bool Setup(ScriptableRenderer renderer, ShinySSRR ssrFeature, bool isSceneView) { }

		private void UpdateGradientTexture(ref Texture2D tex, AnimationCurve curve, ref float cachedId) { }

		private void UpdateGradientTextures() { }

	}

	public static bool installed; //Field offset: 0x0
	public static bool isDeferredActive; //Field offset: 0x1
	public static bool isSmoothnessMetallicPassActive; //Field offset: 0x2
	public static bool isUsingScreenSpaceNormals; //Field offset: 0x3
	public static bool isEnabled; //Field offset: 0x4
	private static readonly List<ExcludeReflections> excludedReflections; //Field offset: 0x8
	private static readonly List<ShinyTansparentSupport> transparentSupport; //Field offset: 0x10
	public RenderPassEvent renderPassEvent; //Field offset: 0x20
	[Tooltip("Use deferred g-buffers (requires deferred rendering in URP 12 or later)")]
	public bool useDeferred; //Field offset: 0x24
	[Tooltip("Requests screen space normals to be used with Reflections scripts that need them")]
	public bool enableScreenSpaceNormalsPass; //Field offset: 0x25
	[Tooltip("Executes a SmoothnessMetallic pass on shaders that support it in forward rendering path")]
	public bool customSmoothnessMetallicPass; //Field offset: 0x26
	public SmoothnessMetallicPassSource customSmoothnessMetallicPassSource; //Field offset: 0x28
	[Tooltip("Allows Shiny to be executed even if camera has Post Processing option disabled.")]
	public bool ignorePostProcessingOption; //Field offset: 0x2C
	[Tooltip("On which cameras should Shiny effects be applied")]
	public LayerMask cameraLayerMask; //Field offset: 0x30
	[Tooltip("Ignores reflection probes from executing this render feature")]
	public bool ignoreReflectionProbes; //Field offset: 0x34
	private SSRPass renderPass; //Field offset: 0x38
	private SSRBackfacesPass backfacesPass; //Field offset: 0x40
	private SmoothnessMetallicPass smoothnessMetallicPass; //Field offset: 0x48
	private DepthRenderPass depthRenderPass; //Field offset: 0x50
	private SkyboxBaker skyboxBaker; //Field offset: 0x58

	private static ShinySSRR() { }

	public ShinySSRR() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	private void CheckSkyboxBaker() { }

	public virtual void Create() { }

	private void OnDestroy() { }

	public void Refresh() { }

	public static void RegisterExcludeReflections(ExcludeReflections o) { }

	public static void RegisterTransparentSupport(ShinyTansparentSupport o) { }

	public static void UnregisterExcludeReflections(ExcludeReflections o) { }

	public static void UnregisterTransparentSupport(ShinyTansparentSupport o) { }

}

