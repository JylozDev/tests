namespace Utils.ShinySSRR.Runtime.Extension;

public static class ShinySSRRExtension
{
	private static readonly int DoubleRenderersTexture; //Field offset: 0x0
	private static readonly int DoubleRenderersTextureRawDepthBuffer; //Field offset: 0x4
	private static readonly int DoubleRenderersDepthTexture; //Field offset: 0x8
	private static readonly int _ssrMetallicWorkflow; //Field offset: 0xC
	private static readonly List<ShaderTagId> ShaderTagIds; //Field offset: 0x10
	private static Material _copyDepthBufferMaterial; //Field offset: 0x18
	private static ProfilingSampler _profilingSamplerRenderDoubleRenderers; //Field offset: 0x20
	private static ProfilingSampler _profilingSamplerCopyDepthBuffer; //Field offset: 0x28
	private static Nullable<FilteringSettings> _filteringSettings; //Field offset: 0x30

	private static ShinySSRRExtension() { }

	public static void CleanUp() { }

	private static void CopyDepthBuffer(CommandBuffer commandBuffer, RenderTextureDescriptor desc) { }

	public static RendererListHandle CreateDoubleRenderersRendererList(RenderGraph renderGraph, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData) { }

	public static void DrawDoubleRenderersReflection(CommandBuffer commandBuffer, RenderTextureDescriptor sourceDesc, RendererListHandle rendererListHandle) { }

	public static void EnableMetallicWorkflow(Material material, bool enable) { }

	public static void FrameCleanUp(CommandBuffer commandBuffer) { }

	private static void FullScreenBlit(CommandBuffer commandBuffer, RenderTargetIdentifier destination, int pass) { }

	public static ReflectionsWorkflow GetReflectionsWorkflow(ReflectionsWorkflowParameter parameter) { }

	public static void SetDefaultSSRRayCastDataPacked(CommandBuffer cmd) { }

	public static void SetResultSSRRaycastDataPacked(CommandBuffer cmd, bool usingDeferredPass, bool isSmoothnessMetallicPassActive, int count, bool useReflectionsScripts) { }

	public static void Setup() { }

}

