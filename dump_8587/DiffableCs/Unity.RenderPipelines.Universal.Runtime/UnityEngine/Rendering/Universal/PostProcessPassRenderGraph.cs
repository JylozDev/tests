namespace UnityEngine.Rendering.Universal;

internal class PostProcessPassRenderGraph
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<UpdateCameraResolutionPassData, UnsafeGraphContext> <>9__45_0; //Field offset: 0x8
		public static BaseRenderFunc<StopNaNsPassData, RasterGraphContext> <>9__53_0; //Field offset: 0x10
		public static BaseRenderFunc<SMAASetupPassData, RasterGraphContext> <>9__56_0; //Field offset: 0x18
		public static BaseRenderFunc<SMAAPassData, RasterGraphContext> <>9__56_1; //Field offset: 0x20
		public static BaseRenderFunc<SMAAPassData, RasterGraphContext> <>9__56_2; //Field offset: 0x28
		public static BaseRenderFunc<SMAAPassData, RasterGraphContext> <>9__56_3; //Field offset: 0x30
		public static BaseRenderFunc<BloomPassData, UnsafeGraphContext> <>9__64_0; //Field offset: 0x38
		public static BaseRenderFunc<BloomPassData, UnsafeGraphContext> <>9__65_0; //Field offset: 0x40
		public static BaseRenderFunc<BloomPassData, UnsafeGraphContext> <>9__66_0; //Field offset: 0x48
		public static BaseRenderFunc<DoFGaussianPassData, UnsafeGraphContext> <>9__69_0; //Field offset: 0x50
		public static BaseRenderFunc<DoFBokehPassData, UnsafeGraphContext> <>9__73_0; //Field offset: 0x58
		public static BaseRenderFunc<PaniniProjectionPassData, RasterGraphContext> <>9__75_0; //Field offset: 0x60
		public static BaseRenderFunc<MotionBlurPassData, RasterGraphContext> <>9__83_0; //Field offset: 0x68
		public static BaseRenderFunc<LensFlarePassData, UnsafeGraphContext> <>9__86_0; //Field offset: 0x70
		public static Func<Light, Camera, Vector3, Single> <>9__87_1; //Field offset: 0x78
		public static Func<Light, Camera, Vector3, Single> <>9__87_2; //Field offset: 0x80
		public static BaseRenderFunc<LensFlarePassData, UnsafeGraphContext> <>9__87_0; //Field offset: 0x88
		public static BaseRenderFunc<LensFlareScreenSpacePassData, UnsafeGraphContext> <>9__90_0; //Field offset: 0x90
		public static BaseRenderFunc<PostProcessingFinalSetupPassData, RasterGraphContext> <>9__95_0; //Field offset: 0x98
		public static BaseRenderFunc<PostProcessingFinalFSRScalePassData, RasterGraphContext> <>9__97_0; //Field offset: 0xA0
		public static BaseRenderFunc<PostProcessingFinalBlitPassData, RasterGraphContext> <>9__100_0; //Field offset: 0xA8
		public static BaseRenderFunc<UberPostPassData, RasterGraphContext> <>9__104_0; //Field offset: 0xB0
		public static BaseRenderFunc<PostFXSetupPassData, RasterGraphContext> <>9__106_0; //Field offset: 0xB8

		private static <>c() { }

		public <>c() { }

		internal void <BloomDual>b__66_0(BloomPassData data, UnsafeGraphContext context) { }

		internal void <BloomGaussian>b__64_0(BloomPassData data, UnsafeGraphContext context) { }

		internal void <BloomKawase>b__65_0(BloomPassData data, UnsafeGraphContext context) { }

		internal void <LensFlareDataDrivenComputeOcclusion>b__86_0(LensFlarePassData data, UnsafeGraphContext ctx) { }

		internal void <RenderDoFBokeh>b__73_0(DoFBokehPassData data, UnsafeGraphContext context) { }

		internal void <RenderDoFGaussian>b__69_0(DoFGaussianPassData data, UnsafeGraphContext context) { }

		internal void <RenderFinalBlit>b__100_0(PostProcessingFinalBlitPassData data, RasterGraphContext context) { }

		internal void <RenderFinalFSRScale>b__97_0(PostProcessingFinalFSRScalePassData data, RasterGraphContext context) { }

		internal void <RenderFinalSetup>b__95_0(PostProcessingFinalSetupPassData data, RasterGraphContext context) { }

		internal void <RenderLensFlareDataDriven>b__87_0(LensFlarePassData data, UnsafeGraphContext ctx) { }

		internal float <RenderLensFlareDataDriven>b__87_1(Light light, Camera cam, Vector3 wo) { }

		internal float <RenderLensFlareDataDriven>b__87_2(Light light, Camera cam, Vector3 wo) { }

		internal void <RenderLensFlareScreenSpace>b__90_0(LensFlareScreenSpacePassData data, UnsafeGraphContext context) { }

		internal void <RenderMotionBlur>b__83_0(MotionBlurPassData data, RasterGraphContext context) { }

		internal void <RenderPaniniProjection>b__75_0(PaniniProjectionPassData data, RasterGraphContext context) { }

		internal void <RenderPostProcessingRenderGraph>b__106_0(PostFXSetupPassData data, RasterGraphContext context) { }

		internal void <RenderSMAA>b__56_0(SMAASetupPassData data, RasterGraphContext context) { }

		internal void <RenderSMAA>b__56_1(SMAAPassData data, RasterGraphContext context) { }

		internal void <RenderSMAA>b__56_2(SMAAPassData data, RasterGraphContext context) { }

		internal void <RenderSMAA>b__56_3(SMAAPassData data, RasterGraphContext context) { }

		internal void <RenderStopNaN>b__53_0(StopNaNsPassData data, RasterGraphContext context) { }

		internal void <RenderUberPost>b__104_0(UberPostPassData data, RasterGraphContext context) { }

		internal void <UpdateCameraResolution>b__45_0(UpdateCameraResolutionPassData data, UnsafeGraphContext ctx) { }

	}

	public struct BloomMaterialParams
	{
		internal Vector4 parameters; //Field offset: 0x0
		internal Vector4 parameters2; //Field offset: 0x10
		internal BloomFilterMode bloomFilter; //Field offset: 0x20
		internal bool highQualityFiltering; //Field offset: 0x24
		internal bool enableAlphaOutput; //Field offset: 0x25

		internal bool Equals(ref BloomMaterialParams other) { }

	}

	private class BloomPassData
	{
		internal int mipCount; //Field offset: 0x10
		internal Material material; //Field offset: 0x18
		internal Material[] upsampleMaterials; //Field offset: 0x20
		internal TextureHandle sourceTexture; //Field offset: 0x28
		internal TextureHandle[] bloomMipUp; //Field offset: 0x38
		internal TextureHandle[] bloomMipDown; //Field offset: 0x40

		public BloomPassData() { }

	}

	public static class Constants
	{
		public const int k_MaxPyramidSize = 16; //Field offset: 0x0
		public const int k_GaussianDoFPassComputeCoc = 0; //Field offset: 0x0
		public const int k_GaussianDoFPassDownscalePrefilter = 1; //Field offset: 0x0
		public const int k_GaussianDoFPassBlurH = 2; //Field offset: 0x0
		public const int k_GaussianDoFPassBlurV = 3; //Field offset: 0x0
		public const int k_GaussianDoFPassComposite = 4; //Field offset: 0x0
		public const int k_BokehDoFPassComputeCoc = 0; //Field offset: 0x0
		public const int k_BokehDoFPassDownscalePrefilter = 1; //Field offset: 0x0
		public const int k_BokehDoFPassBlur = 2; //Field offset: 0x0
		public const int k_BokehDoFPassPostFilter = 3; //Field offset: 0x0
		public const int k_BokehDoFPassComposite = 4; //Field offset: 0x0

	}

	private class DoFBokehPassData
	{
		internal Vector4[] bokehKernel; //Field offset: 0x10
		internal int downSample; //Field offset: 0x18
		internal float uvMargin; //Field offset: 0x1C
		internal Vector4 cocParams; //Field offset: 0x20
		internal bool useFastSRGBLinearConversion; //Field offset: 0x30
		internal TextureHandle sourceTexture; //Field offset: 0x34
		internal TextureHandle depthTexture; //Field offset: 0x44
		internal Material material; //Field offset: 0x58
		internal Material materialCoC; //Field offset: 0x60
		internal TextureHandle halfCoCTexture; //Field offset: 0x68
		internal TextureHandle fullCoCTexture; //Field offset: 0x78
		internal TextureHandle pingTexture; //Field offset: 0x88
		internal TextureHandle pongTexture; //Field offset: 0x98
		internal TextureHandle destination; //Field offset: 0xA8

		public DoFBokehPassData() { }

	}

	private class DoFGaussianPassData
	{
		internal int downsample; //Field offset: 0x10
		internal RenderingData renderingData; //Field offset: 0x18
		internal Vector3 cocParams; //Field offset: 0x40
		internal bool highQualitySamplingValue; //Field offset: 0x4C
		internal TextureHandle sourceTexture; //Field offset: 0x50
		internal TextureHandle depthTexture; //Field offset: 0x60
		internal Material material; //Field offset: 0x70
		internal Material materialCoC; //Field offset: 0x78
		internal TextureHandle halfCoCTexture; //Field offset: 0x80
		internal TextureHandle fullCoCTexture; //Field offset: 0x90
		internal TextureHandle pingTexture; //Field offset: 0xA0
		internal TextureHandle pongTexture; //Field offset: 0xB0
		internal RenderTargetIdentifier[] multipleRenderTargets; //Field offset: 0xC0
		internal TextureHandle destination; //Field offset: 0xC8

		public DoFGaussianPassData() { }

	}

	internal struct FinalBlitSettings
	{
		public bool isFxaaEnabled; //Field offset: 0x0
		public bool isFsrEnabled; //Field offset: 0x1
		public bool isTaaSharpeningEnabled; //Field offset: 0x2
		public bool requireHDROutput; //Field offset: 0x3
		public bool isAlphaOutputEnabled; //Field offset: 0x4
		public Operation hdrOperations; //Field offset: 0x8

		public static FinalBlitSettings Create() { }

	}

	private class LensFlarePassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal UniversalCameraData cameraData; //Field offset: 0x20
		internal Material material; //Field offset: 0x28
		internal Rect viewport; //Field offset: 0x30
		internal float paniniDistance; //Field offset: 0x40
		internal float paniniCropToFit; //Field offset: 0x44
		internal float width; //Field offset: 0x48
		internal float height; //Field offset: 0x4C
		internal bool usePanini; //Field offset: 0x50

		public LensFlarePassData() { }

	}

	private class LensFlareScreenSpacePassData
	{
		internal TextureHandle streakTmpTexture; //Field offset: 0x10
		internal TextureHandle streakTmpTexture2; //Field offset: 0x20
		internal TextureHandle originalBloomTexture; //Field offset: 0x30
		internal TextureHandle screenSpaceLensFlareBloomMipTexture; //Field offset: 0x40
		internal TextureHandle result; //Field offset: 0x50
		internal int actualWidth; //Field offset: 0x60
		internal int actualHeight; //Field offset: 0x64
		internal Camera camera; //Field offset: 0x68
		internal Material material; //Field offset: 0x70
		internal ScreenSpaceLensFlare lensFlareScreenSpace; //Field offset: 0x78
		internal int downsample; //Field offset: 0x80

		public LensFlareScreenSpacePassData() { }

	}

	private class MotionBlurPassData
	{
		internal TextureHandle sourceTexture; //Field offset: 0x10
		internal TextureHandle motionVectors; //Field offset: 0x20
		internal Material material; //Field offset: 0x30
		internal int passIndex; //Field offset: 0x38
		internal Camera camera; //Field offset: 0x40
		internal XRPass xr; //Field offset: 0x48
		internal float intensity; //Field offset: 0x50
		internal float clamp; //Field offset: 0x54
		internal bool enableAlphaOutput; //Field offset: 0x58

		public MotionBlurPassData() { }

	}

	private class PaniniProjectionPassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal Material material; //Field offset: 0x30
		internal Vector4 paniniParams; //Field offset: 0x38
		internal bool isPaniniGeneric; //Field offset: 0x48

		public PaniniProjectionPassData() { }

	}

	private class PostFXSetupPassData
	{

		public PostFXSetupPassData() { }

	}

	private class PostProcessingFinalBlitPassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal Material material; //Field offset: 0x30
		internal UniversalCameraData cameraData; //Field offset: 0x38
		internal FinalBlitSettings settings; //Field offset: 0x40

		public PostProcessingFinalBlitPassData() { }

	}

	private class PostProcessingFinalFSRScalePassData
	{
		internal TextureHandle sourceTexture; //Field offset: 0x10
		internal Material material; //Field offset: 0x20
		internal bool enableAlphaOutput; //Field offset: 0x28
		internal Vector2 fsrInputSize; //Field offset: 0x2C
		internal Vector2 fsrOutputSize; //Field offset: 0x34

		public PostProcessingFinalFSRScalePassData() { }

	}

	private class PostProcessingFinalSetupPassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal Material material; //Field offset: 0x30
		internal UniversalCameraData cameraData; //Field offset: 0x38
		internal bool isActiveTargetBackBuffer; //Field offset: 0x40

		public PostProcessingFinalSetupPassData() { }

	}

	public static class ShaderConstants
	{
		public static readonly int _CameraDepthTextureID; //Field offset: 0x0
		public static readonly int _StencilRef; //Field offset: 0x4
		public static readonly int _StencilMask; //Field offset: 0x8
		public static readonly int _ColorTexture; //Field offset: 0xC
		public static readonly int _Params; //Field offset: 0x10
		public static readonly int _Params2; //Field offset: 0x14
		public static readonly int _ViewProjM; //Field offset: 0x18
		public static readonly int _PrevViewProjM; //Field offset: 0x1C
		public static readonly int _ViewProjMStereo; //Field offset: 0x20
		public static readonly int _PrevViewProjMStereo; //Field offset: 0x24
		public static readonly int _FullscreenProjMat; //Field offset: 0x28
		public static readonly int _FullCoCTexture; //Field offset: 0x2C
		public static readonly int _HalfCoCTexture; //Field offset: 0x30
		public static readonly int _DofTexture; //Field offset: 0x34
		public static readonly int _CoCParams; //Field offset: 0x38
		public static readonly int _BokehKernel; //Field offset: 0x3C
		public static readonly int _BokehConstants; //Field offset: 0x40
		public static readonly int _DownSampleScaleFactor; //Field offset: 0x44
		public static readonly int _Metrics; //Field offset: 0x48
		public static readonly int _AreaTexture; //Field offset: 0x4C
		public static readonly int _SearchTexture; //Field offset: 0x50
		public static readonly int _BlendTexture; //Field offset: 0x54
		public static readonly int _SourceTexLowMip; //Field offset: 0x58
		public static readonly int _Bloom_Params; //Field offset: 0x5C
		public static readonly int _Bloom_Texture; //Field offset: 0x60
		public static readonly int _LensDirt_Texture; //Field offset: 0x64
		public static readonly int _LensDirt_Params; //Field offset: 0x68
		public static readonly int _LensDirt_Intensity; //Field offset: 0x6C
		public static readonly int _Distortion_Params1; //Field offset: 0x70
		public static readonly int _Distortion_Params2; //Field offset: 0x74
		public static readonly int _Chroma_Params; //Field offset: 0x78
		public static readonly int _Vignette_Params1; //Field offset: 0x7C
		public static readonly int _Vignette_Params2; //Field offset: 0x80
		public static readonly int _Vignette_ParamsXR; //Field offset: 0x84
		public static readonly int _InternalLut; //Field offset: 0x88
		public static readonly int _Lut_Params; //Field offset: 0x8C
		public static readonly int _UserLut; //Field offset: 0x90
		public static readonly int _UserLut_Params; //Field offset: 0x94

		private static ShaderConstants() { }

	}

	private class SMAAPassData
	{
		internal TextureHandle sourceTexture; //Field offset: 0x10
		internal TextureHandle blendTexture; //Field offset: 0x20
		internal Material material; //Field offset: 0x30

		public SMAAPassData() { }

	}

	private class SMAASetupPassData
	{
		internal Vector4 metrics; //Field offset: 0x10
		internal Texture2D areaTexture; //Field offset: 0x20
		internal Texture2D searchTexture; //Field offset: 0x28
		internal float stencilRef; //Field offset: 0x30
		internal float stencilMask; //Field offset: 0x34
		internal AntialiasingQuality antialiasingQuality; //Field offset: 0x38
		internal Material material; //Field offset: 0x40

		public SMAASetupPassData() { }

	}

	private class StopNaNsPassData
	{
		internal TextureHandle sourceTexture; //Field offset: 0x10
		internal Material stopNaN; //Field offset: 0x20

		public StopNaNsPassData() { }

	}

	private class UberPostPassData
	{
		internal TextureHandle destinationTexture; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal TextureHandle lutTexture; //Field offset: 0x30
		internal TextureHandle bloomTexture; //Field offset: 0x40
		internal Vector4 lutParams; //Field offset: 0x50
		internal TextureHandle userLutTexture; //Field offset: 0x60
		internal Vector4 userLutParams; //Field offset: 0x70
		internal Material material; //Field offset: 0x80
		internal UniversalCameraData cameraData; //Field offset: 0x88
		internal TonemappingMode toneMappingMode; //Field offset: 0x90
		internal bool isHdrGrading; //Field offset: 0x94
		internal bool isBackbuffer; //Field offset: 0x95
		internal bool enableAlphaOutput; //Field offset: 0x96
		internal bool isActiveTargetBackBuffer; //Field offset: 0x97

		public UberPostPassData() { }

	}

	private class UberSetupBloomPassData
	{
		internal Vector4 bloomParams; //Field offset: 0x10
		internal Vector4 dirtScaleOffset; //Field offset: 0x20
		internal float dirtIntensity; //Field offset: 0x30
		internal Texture dirtTexture; //Field offset: 0x38
		internal bool highQualityFilteringValue; //Field offset: 0x40
		internal TextureHandle bloomTexture; //Field offset: 0x44
		internal Material uberMaterial; //Field offset: 0x58

		public UberSetupBloomPassData() { }

	}

	private class UpdateCameraResolutionPassData
	{
		internal Vector2Int newCameraTargetSize; //Field offset: 0x10

		public UpdateCameraResolutionPassData() { }

	}

	private const string _UpscaledColorTargetName = "_CameraColorUpscaledSTP"; //Field offset: 0x0
	private const string _TemporalAATargetName = "_TemporalAATarget"; //Field offset: 0x0
	private PostProcessMaterialLibrary m_Materials; //Field offset: 0x10
	private DepthOfField m_DepthOfField; //Field offset: 0x18
	private MotionBlur m_MotionBlur; //Field offset: 0x20
	private PaniniProjection m_PaniniProjection; //Field offset: 0x28
	private Bloom m_Bloom; //Field offset: 0x30
	private ScreenSpaceLensFlare m_LensFlareScreenSpace; //Field offset: 0x38
	private LensDistortion m_LensDistortion; //Field offset: 0x40
	private ChromaticAberration m_ChromaticAberration; //Field offset: 0x48
	private Vignette m_Vignette; //Field offset: 0x50
	private ColorLookup m_ColorLookup; //Field offset: 0x58
	private ColorAdjustments m_ColorAdjustments; //Field offset: 0x60
	private Tonemapping m_Tonemapping; //Field offset: 0x68
	private FilmGrain m_FilmGrain; //Field offset: 0x70
	private String[] m_BloomMipDownName; //Field offset: 0x78
	private String[] m_BloomMipUpName; //Field offset: 0x80
	private TextureHandle[] _BloomMipUp; //Field offset: 0x88
	private TextureHandle[] _BloomMipDown; //Field offset: 0x90
	private RTHandle m_UserLut; //Field offset: 0x98
	private RTHandle m_InternalLut; //Field offset: 0xA0
	private readonly GraphicsFormat m_SMAAEdgeFormat; //Field offset: 0xA8
	private readonly GraphicsFormat m_BloomColorFormat; //Field offset: 0xAC
	private BloomMaterialParams m_BloomParamsPrev; //Field offset: 0xB0
	private readonly GraphicsFormat m_GaussianCoCFormat; //Field offset: 0xD8
	private readonly GraphicsFormat m_GaussianDoFColorFormat; //Field offset: 0xDC
	private Vector4[] m_BokehKernel; //Field offset: 0xE0
	private int m_BokehHash; //Field offset: 0xE8
	private float m_BokehMaxRadius; //Field offset: 0xEC
	private float m_BokehRCPAspect; //Field offset: 0xF0
	private readonly GraphicsFormat m_LensFlareScreenSpaceColorFormat; //Field offset: 0xF4
	private int m_DitheringTextureIndex; //Field offset: 0xF8
	private bool m_HasFinalPass; //Field offset: 0xFC
	private bool m_EnableColorEncodingIfNeeded; //Field offset: 0xFD
	private bool m_UseFastSRGBLinearConversion; //Field offset: 0xFE
	private bool m_SupportScreenSpaceLensFlare; //Field offset: 0xFF
	private bool m_SupportDataDrivenLensFlare; //Field offset: 0x100

	public PostProcessPassRenderGraph(PostProcessData data, GraphicsFormat requestPostProColorFormat) { }

	private TextureHandle BloomDual(RenderGraph renderGraph, TextureHandle source, int mipCount) { }

	private TextureHandle BloomGaussian(RenderGraph renderGraph, TextureHandle source, int mipCount) { }

	private TextureHandle BloomKawase(RenderGraph renderGraph, TextureHandle source, int mipCount) { }

	public int CalcBloomMipCount(Bloom bloom, Vector2Int bloomResolution) { }

	public Vector2Int CalcBloomResolution(Bloom bloom, in TextureDesc bloomSourceDesc) { }

	private static Vector2 CalcCropExtents(Camera camera, float d, int width, int height) { }

	private static Vector2 CalcViewExtents(Camera camera, int width, int height) { }

	public void Cleanup() { }

	internal static TextureHandle CreateCompatibleTexture(RenderGraph renderGraph, in TextureHandle source, string name, bool clear, FilterMode filterMode) { }

	internal static TextureHandle CreateCompatibleTexture(RenderGraph renderGraph, in TextureDesc desc, string name, bool clear, FilterMode filterMode) { }

	public void Dispose() { }

	internal static RenderTextureDescriptor GetCompatibleDescriptor(RenderTextureDescriptor desc, int width, int height, GraphicsFormat format, GraphicsFormat depthStencilFormat = 0) { }

	internal static TextureDesc GetCompatibleDescriptor(TextureDesc desc) { }

	internal static TextureDesc GetCompatibleDescriptor(TextureDesc desc, int width, int height, GraphicsFormat format) { }

	private static float GetLensFlareLightAttenuation(Light light, Camera cam, Vector3 wo) { }

	private static float GetMaxBokehRadiusInPixels(float viewportHeight) { }

	private static bool IsAlphaFormat(GraphicsFormat format) { }

	private static bool IsHDRFormat(GraphicsFormat format) { }

	private void LensFlareDataDrivenComputeOcclusion(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, in TextureDesc srcDesc) { }

	internal static void MakeCompatible(ref TextureDesc desc) { }

	private void PrepareBokehKernel(float maxRadius, float rcpAspect) { }

	public void RenderBloomTexture(RenderGraph renderGraph, in TextureHandle source, out TextureHandle destination, bool enableAlphaOutput) { }

	public void RenderDoF(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, in TextureHandle source, out TextureHandle destination) { }

	public void RenderDoFBokeh(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, in TextureHandle source, in TextureHandle destination, ref Material dofMaterial) { }

	public void RenderDoFGaussian(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, in TextureHandle source, TextureHandle destination, ref Material dofMaterial) { }

	public void RenderFinalBlit(RenderGraph renderGraph, UniversalCameraData cameraData, in TextureHandle source, in TextureHandle overlayUITexture, in TextureHandle postProcessingTarget, ref FinalBlitSettings settings) { }

	public void RenderFinalFSRScale(RenderGraph renderGraph, in TextureHandle source, in TextureDesc srcDesc, in TextureHandle destination, in TextureDesc dstDesc, bool enableAlphaOutput) { }

	public void RenderFinalPassRenderGraph(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle source, in TextureHandle overlayUITexture, in TextureHandle postProcessingTarget, bool enableColorEncodingIfNeeded) { }

	public void RenderFinalSetup(RenderGraph renderGraph, UniversalCameraData cameraData, in TextureHandle source, in TextureHandle destination, ref FinalBlitSettings settings, bool isActiveTargetBackBuffer) { }

	public void RenderLensFlareDataDriven(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, in TextureHandle destination, in TextureDesc srcDesc) { }

	public TextureHandle RenderLensFlareScreenSpace(RenderGraph renderGraph, Camera camera, in TextureDesc srcDesc, TextureHandle originalBloomTexture, TextureHandle screenSpaceLensFlareBloomMipTexture, bool sameBloomInputOutputTex) { }

	public void RenderMotionBlur(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, in TextureHandle source, out TextureHandle destination) { }

	public void RenderPaniniProjection(RenderGraph renderGraph, Camera camera, in TextureHandle source, out TextureHandle destination) { }

	public void RenderPostProcessingRenderGraph(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle activeCameraColorTexture, in TextureHandle lutTexture, in TextureHandle overlayUITexture, in TextureHandle postProcessingTarget, bool hasFinalPass, bool resolveToDebugScreen, bool enableColorEndingIfNeeded) { }

	public void RenderSMAA(RenderGraph renderGraph, UniversalResourceData resourceData, AntialiasingQuality antialiasingQuality, in TextureHandle source, out TextureHandle SMAATarget) { }

	public void RenderStopNaN(RenderGraph renderGraph, in TextureHandle activeCameraColor, out TextureHandle stopNaNTarget) { }

	private void RenderSTP(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, ref TextureHandle source, out TextureHandle destination) { }

	private void RenderTemporalAA(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, ref TextureHandle source, out TextureHandle destination) { }

	public void RenderUberPost(RenderGraph renderGraph, ContextContainer frameData, UniversalCameraData cameraData, UniversalPostProcessingData postProcessingData, in TextureHandle sourceTexture, in TextureHandle destTexture, in TextureHandle lutTexture, in TextureHandle bloomTexture, in TextureHandle overlayUITexture, bool requireHDROutput, bool enableAlphaOutput) { }

	private static bool RequireHDROutput(UniversalCameraData cameraData) { }

	private bool RequireSRGBConversionBlitToBackBuffer(bool requireSrgbConversion) { }

	private static void ScaleViewport(RasterCommandBuffer cmd, RTHandle sourceTextureHdl, RTHandle dest, UniversalCameraData cameraData, bool isActiveTargetBackBuffer) { }

	private static void ScaleViewportAndBlit(in RasterGraphContext context, in TextureHandle source, in TextureHandle destination, UniversalCameraData cameraData, Material material, bool isActiveTargetBackBuffer) { }

	private static void ScaleViewportAndDrawVisibilityMesh(in RasterGraphContext context, in TextureHandle source, in TextureHandle destination, UniversalCameraData cameraData, Material material, bool isActiveTargetBackBuffer) { }

	private void SetupChromaticAberration(Material material) { }

	private void SetupDithering(UniversalCameraData cameraData, Material material) { }

	private void SetupGrain(UniversalCameraData cameraData, Material material) { }

	private void SetupHDROutput(HDRDisplayInformation hdrDisplayInformation, ColorGamut hdrDisplayColorGamut, Material material, Operation hdrOperations, bool rendersOverlayUI) { }

	private void SetupLensDistortion(Material material, bool isSceneView) { }

	private void SetupVignette(Material material, XRPass xrPass, int width, int height) { }

	private TextureHandle TryGetCachedUserLutTextureHandle(RenderGraph renderGraph) { }

	public void UberPostSetupBloomPass(RenderGraph rendergraph, Material uberMaterial, in TextureDesc srcDesc) { }

	private void UpdateCameraResolution(RenderGraph renderGraph, UniversalCameraData cameraData, Vector2Int newCameraTargetSize) { }

	internal static void UpdateMotionBlurMatrices(ref Material material, Camera camera, XRPass xr) { }

}

