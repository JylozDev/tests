namespace HorizonBasedAmbientOcclusion;

[AddComponentMenu("Image Effects/HBAO")]
[ExecuteInEditMode]
[ImageEffectAllowedInSceneView]
[RequireComponent(typeof(Camera))]
public class HBAO : MonoBehaviour
{
	internal struct AOSettings
	{
		[Range(0.25, 5)]
		[Space(6)]
		[Tooltip("AO radius: this is the distance outside which occluders are ignored.")]
		public float radius; //Field offset: 0x0
		[Range(16, 256)]
		[Tooltip("Maximum radius in pixels: this prevents the radius to grow too much with close-up object and impact on performances.")]
		public float maxRadiusPixels; //Field offset: 0x4
		[Range(0, 0.5)]
		[Tooltip("For low-tessellated geometry, occlusion variations tend to appear at creases and ridges, which betray the underlying tessellation. To remove these artifacts, we use an angle bias parameter which restricts the hemisphere.")]
		public float bias; //Field offset: 0x8
		[Range(0, 4)]
		[Tooltip("This value allows to scale up the ambient occlusion values.")]
		public float intensity; //Field offset: 0xC
		[Tooltip("Enable/disable MultiBounce approximation.")]
		public bool useMultiBounce; //Field offset: 0x10
		[Range(0, 1)]
		[Tooltip("MultiBounce approximation influence.")]
		public float multiBounceInfluence; //Field offset: 0x14
		[Range(0, 1)]
		[Tooltip("The amount of AO offscreen samples are contributing.")]
		public float offscreenSamplesContribution; //Field offset: 0x18
		[Space(10)]
		[Tooltip("The max distance to display AO.")]
		public float maxDistance; //Field offset: 0x1C
		[Tooltip("The distance before max distance at which AO start to decrease.")]
		public float distanceFalloff; //Field offset: 0x20
		[Space(10)]
		[Tooltip("The type of per pixel normals to use.")]
		public PerPixelNormals perPixelNormals; //Field offset: 0x24
		[Space(10)]
		[Tooltip("This setting allow you to set the base color if the AO, the alpha channel value is unused.")]
		public Color baseColor; //Field offset: 0x28

		public static AOSettings defaults
		{
			 get { } //Length: 78
		}

		public static AOSettings get_defaults() { }

	}

	internal struct BlurSettings
	{
		[Space(6)]
		[Tooltip("The type of blur to use.")]
		public BlurType type; //Field offset: 0x0
		[Range(0, 16)]
		[Space(10)]
		[Tooltip("This parameter controls the depth-dependent weight of the bilateral filter, to avoid bleeding across edges. A zero sharpness is a pure Gaussian blur. Increasing the blur sharpness removes bleeding by using lower weights for samples with large depth delta from the current pixel.")]
		public float sharpness; //Field offset: 0x4

		public static BlurSettings defaults
		{
			 get { } //Length: 22
		}

		public static BlurSettings get_defaults() { }

	}

	internal enum BlurType : int
	{
		None = 0,
		Narrow = 1,
		Medium = 2,
		Wide = 3,
		ExtraWide = 4,
	}

	internal struct ColorBleedingSettings
	{
		[Space(6)]
		public bool enabled; //Field offset: 0x0
		[Range(0, 4)]
		[Space(10)]
		[Tooltip("This value allows to control the saturation of the color bleeding.")]
		public float saturation; //Field offset: 0x4
		[Range(0, 32)]
		[Tooltip("This value allows to scale the contribution of the color bleeding samples.")]
		public float albedoMultiplier; //Field offset: 0x8
		[Range(0, 1)]
		[Tooltip("Use masking on emissive pixels")]
		public float brightnessMask; //Field offset: 0xC
		[MinMaxSlider(0, 2)]
		[Tooltip("Brightness level where masking starts/ends")]
		public Vector2 brightnessMaskRange; //Field offset: 0x10

		public static ColorBleedingSettings defaults
		{
			 get { } //Length: 44
		}

		public static ColorBleedingSettings get_defaults() { }

	}

	internal enum DebugMode : int
	{
		Disabled = 0,
		AOOnly = 1,
		ColorBleedingOnly = 2,
		SplitWithoutAOAndWithAO = 3,
		SplitWithAOAndAOOnly = 4,
		SplitWithoutAOAndAOOnly = 5,
		ViewNormals = 6,
	}

	internal enum Deinterleaving : int
	{
		Disabled = 0,
		x4 = 1,
	}

	internal struct GeneralSettings
	{
		[Space(6)]
		[Tooltip("The stage the AO is injected into the rendering pipeline.")]
		public PipelineStage pipelineStage; //Field offset: 0x0
		[Space(10)]
		[Tooltip("The quality of the AO.")]
		public Quality quality; //Field offset: 0x4
		[Tooltip("The deinterleaving factor.")]
		public Deinterleaving deinterleaving; //Field offset: 0x8
		[Tooltip("The resolution at which the AO is calculated.")]
		public Resolution resolution; //Field offset: 0xC
		[Space(10)]
		[Tooltip("The type of noise to use.")]
		public NoiseType noiseType; //Field offset: 0x10
		[Space(10)]
		[Tooltip("The debug mode actually displayed on screen.")]
		public DebugMode debugMode; //Field offset: 0x14

		public static GeneralSettings defaults
		{
			 get { } //Length: 23
		}

		public static GeneralSettings get_defaults() { }

	}

	private static class MersenneTwister
	{
		public static Single[] Numbers; //Field offset: 0x0

		private static MersenneTwister() { }

	}

	internal class MinMaxSliderAttribute : PropertyAttribute
	{
		public readonly float max; //Field offset: 0x18
		public readonly float min; //Field offset: 0x1C

		public MinMaxSliderAttribute(float min, float max) { }

	}

	internal enum NoiseType : int
	{
		Dither = 0,
		InterleavedGradientNoise = 1,
		SpatialDistribution = 2,
	}

	private static class Pass
	{
		public const int AO = 0; //Field offset: 0x0
		public const int AO_Deinterleaved = 1; //Field offset: 0x0
		public const int Deinterleave_Depth = 2; //Field offset: 0x0
		public const int Deinterleave_Normals = 3; //Field offset: 0x0
		public const int Atlas_AO_Deinterleaved = 4; //Field offset: 0x0
		public const int Reinterleave_AO = 5; //Field offset: 0x0
		public const int Blur = 6; //Field offset: 0x0
		public const int Temporal_Filter = 7; //Field offset: 0x0
		public const int Copy = 8; //Field offset: 0x0
		public const int Composite = 9; //Field offset: 0x0
		public const int Composite_AfterLighting = 10; //Field offset: 0x0
		public const int Composite_BeforeReflections = 11; //Field offset: 0x0
		public const int Composite_BlendAO = 12; //Field offset: 0x0
		public const int Composite_BlendCB = 13; //Field offset: 0x0
		public const int Debug_ViewNormals = 14; //Field offset: 0x0

	}

	internal enum PerPixelNormals : int
	{
		GBuffer = 0,
		Camera = 1,
		Reconstruct = 2,
	}

	internal enum PipelineStage : int
	{
		BeforeImageEffectsOpaque = 0,
		AfterLighting = 1,
		BeforeReflections = 2,
	}

	internal enum Preset : int
	{
		FastestPerformance = 0,
		FastPerformance = 1,
		Normal = 2,
		HighQuality = 3,
		HighestQuality = 4,
		Custom = 5,
	}

	internal struct Presets
	{
		public Preset preset; //Field offset: 0x0

		public static Presets defaults
		{
			 get { } //Length: 6
		}

		public static Presets get_defaults() { }

	}

	internal enum Quality : int
	{
		Lowest = 0,
		Low = 1,
		Medium = 2,
		High = 3,
		Highest = 4,
	}

	internal enum Resolution : int
	{
		Full = 0,
		Half = 1,
	}

	[AttributeUsage(AttributeTargets::Field (256))]
	internal class SettingsGroup : Attribute
	{

		public SettingsGroup() { }

	}

	private static class ShaderProperties
	{
		public static int mainTex; //Field offset: 0x0
		public static int hbaoTex; //Field offset: 0x4
		public static int tempTex; //Field offset: 0x8
		public static int tempTex2; //Field offset: 0xC
		public static int noiseTex; //Field offset: 0x10
		public static int depthTex; //Field offset: 0x14
		public static int normalsTex; //Field offset: 0x18
		public static Int32[] depthSliceTex; //Field offset: 0x20
		public static Int32[] normalsSliceTex; //Field offset: 0x28
		public static Int32[] aoSliceTex; //Field offset: 0x30
		public static Int32[] deinterleaveOffset; //Field offset: 0x38
		public static int atlasOffset; //Field offset: 0x40
		public static int jitter; //Field offset: 0x44
		public static int uvTransform; //Field offset: 0x48
		public static int inputTexelSize; //Field offset: 0x4C
		public static int aoTexelSize; //Field offset: 0x50
		public static int deinterleavedAOTexelSize; //Field offset: 0x54
		public static int reinterleavedAOTexelSize; //Field offset: 0x58
		public static int uvToView; //Field offset: 0x5C
		public static int targetScale; //Field offset: 0x60
		public static int radius; //Field offset: 0x64
		public static int maxRadiusPixels; //Field offset: 0x68
		public static int negInvRadius2; //Field offset: 0x6C
		public static int angleBias; //Field offset: 0x70
		public static int aoMultiplier; //Field offset: 0x74
		public static int intensity; //Field offset: 0x78
		public static int multiBounceInfluence; //Field offset: 0x7C
		public static int offscreenSamplesContrib; //Field offset: 0x80
		public static int maxDistance; //Field offset: 0x84
		public static int distanceFalloff; //Field offset: 0x88
		public static int baseColor; //Field offset: 0x8C
		public static int colorBleedSaturation; //Field offset: 0x90
		public static int albedoMultiplier; //Field offset: 0x94
		public static int colorBleedBrightnessMask; //Field offset: 0x98
		public static int colorBleedBrightnessMaskRange; //Field offset: 0x9C
		public static int blurDeltaUV; //Field offset: 0xA0
		public static int blurSharpness; //Field offset: 0xA4
		public static int temporalParams; //Field offset: 0xA8

		private static ShaderProperties() { }

		public static string GetBlurRadiusKeyword(BlurSettings settings) { }

		public static string GetColorBleedingKeyword(ColorBleedingSettings settings) { }

		public static string GetDebugKeyword(GeneralSettings settings) { }

		public static string GetDeinterleavingKeyword(GeneralSettings settings) { }

		public static string GetLightingLogEncodedKeyword(bool hdr) { }

		public static string GetMultibounceKeyword(AOSettings settings) { }

		public static string GetNoiseKeyword(GeneralSettings settings) { }

		public static string GetOffscreenSamplesContributionKeyword(AOSettings settings) { }

		public static string GetOrthographicOrDeferredKeyword(bool orthographic, GeneralSettings settings) { }

		public static string GetPerPixelNormalsKeyword(AOSettings settings) { }

		public static string GetQualityKeyword(GeneralSettings settings) { }

		public static string GetVarianceClippingKeyword(TemporalFilterSettings settings) { }

	}

	internal enum StereoRenderingMode : int
	{
		MultiPass = 0,
		SinglePassInstanced = 1,
	}

	internal struct TemporalFilterSettings
	{
		[Space(6)]
		public bool enabled; //Field offset: 0x0
		[Tooltip("The type of variance clipping to use.")]
		public VarianceClipping varianceClipping; //Field offset: 0x4

		public static TemporalFilterSettings defaults
		{
			 get { } //Length: 374
		}

		public static TemporalFilterSettings get_defaults() { }

	}

	internal enum VarianceClipping : int
	{
		Disabled = 0,
		_4Tap = 1,
		_8Tap = 2,
	}

	private static readonly Vector2[] s_jitter; //Field offset: 0x0
	private static readonly Single[] s_temporalRotations; //Field offset: 0x8
	private static readonly Single[] s_temporalOffsets; //Field offset: 0x10
	public Shader hbaoShader; //Field offset: 0x20
	[SerializeField]
	[SettingsGroup]
	private Presets m_Presets; //Field offset: 0x28
	[SerializeField]
	[SettingsGroup]
	private GeneralSettings m_GeneralSettings; //Field offset: 0x2C
	[SerializeField]
	[SettingsGroup]
	private AOSettings m_AOSettings; //Field offset: 0x44
	[SerializeField]
	[SettingsGroup]
	private TemporalFilterSettings m_TemporalFilterSettings; //Field offset: 0x7C
	[SerializeField]
	[SettingsGroup]
	private BlurSettings m_BlurSettings; //Field offset: 0x84
	[SerializeField]
	[SettingsGroup]
	private ColorBleedingSettings m_ColorBleedingSettings; //Field offset: 0x8C
	[CompilerGenerated]
	private Material <material>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Camera <hbaoCamera>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private CommandBuffer <cmdBuffer>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private int <width>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private int <height>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	private bool <stereoActive>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private int <xrActiveEye>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private StereoRenderingMode <stereoRenderingMode>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private int <screenWidth>k__BackingField; //Field offset: 0xD4
	[CompilerGenerated]
	private int <screenHeight>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private int <aoWidth>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private int <aoHeight>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private int <reinterleavedAoWidth>k__BackingField; //Field offset: 0xE4
	[CompilerGenerated]
	private int <reinterleavedAoHeight>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private int <deinterleavedAoWidth>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	private int <deinterleavedAoHeight>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private int <frameCount>k__BackingField; //Field offset: 0xF4
	[CompilerGenerated]
	private bool <motionVectorsSupported>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private RenderTexture <aoHistoryBuffer>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private RenderTexture <colorBleedingHistoryBuffer>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private Texture2D <noiseTex>k__BackingField; //Field offset: 0x110
	private RenderTextureDescriptor m_sourceDescriptor; //Field offset: 0x118
	private String[] m_ShaderKeywords; //Field offset: 0x150
	private Vector4[] m_UVToViewPerEye; //Field offset: 0x158
	private Single[] m_RadiusPerEye; //Field offset: 0x160
	private bool m_IsCommandBufferDirty; //Field offset: 0x168
	private Mesh m_FullscreenTriangle; //Field offset: 0x170
	private Nullable<PipelineStage> m_PreviousPipelineStage; //Field offset: 0x178
	private Nullable<Resolution> m_PreviousResolution; //Field offset: 0x180
	private Nullable<Deinterleaving> m_PreviousDeinterleaving; //Field offset: 0x188
	private Nullable<DebugMode> m_PreviousDebugMode; //Field offset: 0x190
	private Nullable<NoiseType> m_PreviousNoiseType; //Field offset: 0x198
	private Nullable<BlurType> m_PreviousBlurAmount; //Field offset: 0x1A0
	private int m_PreviousWidth; //Field offset: 0x1A8
	private int m_PreviousHeight; //Field offset: 0x1AC
	private bool m_PreviousAllowHDR; //Field offset: 0x1B0
	private bool m_PreviousUseMultibounce; //Field offset: 0x1B1
	private bool m_PreviousColorBleedingEnabled; //Field offset: 0x1B2
	private bool m_PreviousTemporalFilterEnabled; //Field offset: 0x1B3
	private RenderingPath m_PreviousRenderingPath; //Field offset: 0x1B4
	private StereoRenderingMode m_PrevStereoRenderingMode; //Field offset: 0x1B8

	private int aoHeight
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private RenderTexture aoHistoryBuffer
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public AOSettings aoSettings
	{
		 get { } //Length: 37
		 set { } //Length: 34
	}

	private int aoWidth
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public BlurSettings blurSettings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private CameraEvent cameraEvent
	{
		private get { } //Length: 75
	}

	private CommandBuffer cmdBuffer
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private RenderTexture colorBleedingHistoryBuffer
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public ColorBleedingSettings colorBleedingSettings
	{
		 get { } //Length: 27
		 set { } //Length: 24
	}

	private static RenderTextureFormat colorFormat
	{
		private get { } //Length: 38
	}

	private static RenderTextureFormat defaultHDRRenderTextureFormat
	{
		private get { } //Length: 6
	}

	private int deinterleavedAoHeight
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private int deinterleavedAoWidth
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private static RenderTextureFormat depthFormat
	{
		private get { } //Length: 28
	}

	private int frameCount
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private Mesh fullscreenTriangle
	{
		private get { } //Length: 906
	}

	public GeneralSettings generalSettings
	{
		 get { } //Length: 21
		 set { } //Length: 18
	}

	private Camera hbaoCamera
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private int height
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool isCommandBufferDirty
	{
		private get { } //Length: 949
		private set { } //Length: 7
	}

	private bool isHistoryBufferDirty
	{
		private get { } //Length: 357
	}

	private static bool isLinearColorSpace
	{
		private get { } //Length: 22
	}

	private Material material
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private bool motionVectorsSupported
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private Texture2D noiseTex
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private static RenderTextureFormat normalsFormat
	{
		private get { } //Length: 31
	}

	public Presets presets
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private int reinterleavedAoHeight
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private int reinterleavedAoWidth
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool renderingInSceneView
	{
		private get { } //Length: 39
	}

	private int screenHeight
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private int screenWidth
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private RenderTextureFormat sourceFormat
	{
		private get { } //Length: 108
	}

	private bool stereoActive
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private StereoRenderingMode stereoRenderingMode
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public TemporalFilterSettings temporalFilterSettings
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private int width
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private int xrActiveEye
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private static HBAO() { }

	public HBAO() { }

	private static Vector2 AdjustBrightnessMaskToGammaSpace(Vector2 v) { }

	private void AllocateHistoryBuffers() { }

	private void AO(CommandBuffer cmd) { }

	private static void ApplyFlip(CommandBuffer cmd, bool flip = true) { }

	public void ApplyPreset(Preset preset) { }

	private void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier[] destinations, Material material, int pass = 0) { }

	private void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int pass = 0) { }

	private void BlitFullscreenTriangleWithClear(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, Color clearColor, int pass = 0) { }

	private void Blur(CommandBuffer cmd) { }

	private void BuildCommandBuffer(CommandBuffer cmd, CameraEvent cameraEvent) { }

	private void CheckParameters() { }

	private void ClearCommandBuffer(CommandBuffer cmd) { }

	private void Composite(CommandBuffer cmd, CameraEvent cameraEvent) { }

	private void CompositeAfterLighting(CommandBuffer cmd) { }

	private void CompositeBeforeImageEffectsOpaque(CommandBuffer cmd) { }

	private void CompositeBeforeReflections(CommandBuffer cmd) { }

	private void CompositeDebug(CommandBuffer cmd, int finalPassId = 9) { }

	private void CreateNoiseTexture() { }

	private void DeinterleavedAO(CommandBuffer cmd) { }

	public void EnableColorBleeding(bool enabled = true) { }

	public void EnableMultiBounce(bool enabled = true) { }

	public void EnableTemporalFilter(bool enabled = true) { }

	private void FetchRenderParameters() { }

	[CompilerGenerated]
	private int get_aoHeight() { }

	[CompilerGenerated]
	private RenderTexture get_aoHistoryBuffer() { }

	public AOSettings get_aoSettings() { }

	[CompilerGenerated]
	private int get_aoWidth() { }

	public BlurSettings get_blurSettings() { }

	private CameraEvent get_cameraEvent() { }

	[CompilerGenerated]
	private CommandBuffer get_cmdBuffer() { }

	[CompilerGenerated]
	private RenderTexture get_colorBleedingHistoryBuffer() { }

	public ColorBleedingSettings get_colorBleedingSettings() { }

	private static RenderTextureFormat get_colorFormat() { }

	private static RenderTextureFormat get_defaultHDRRenderTextureFormat() { }

	[CompilerGenerated]
	private int get_deinterleavedAoHeight() { }

	[CompilerGenerated]
	private int get_deinterleavedAoWidth() { }

	private static RenderTextureFormat get_depthFormat() { }

	[CompilerGenerated]
	private int get_frameCount() { }

	private Mesh get_fullscreenTriangle() { }

	public GeneralSettings get_generalSettings() { }

	[CompilerGenerated]
	private Camera get_hbaoCamera() { }

	[CompilerGenerated]
	private int get_height() { }

	private bool get_isCommandBufferDirty() { }

	private bool get_isHistoryBufferDirty() { }

	private static bool get_isLinearColorSpace() { }

	[CompilerGenerated]
	private Material get_material() { }

	[CompilerGenerated]
	private bool get_motionVectorsSupported() { }

	[CompilerGenerated]
	private Texture2D get_noiseTex() { }

	private static RenderTextureFormat get_normalsFormat() { }

	public Presets get_presets() { }

	[CompilerGenerated]
	private int get_reinterleavedAoHeight() { }

	[CompilerGenerated]
	private int get_reinterleavedAoWidth() { }

	private bool get_renderingInSceneView() { }

	[CompilerGenerated]
	private int get_screenHeight() { }

	[CompilerGenerated]
	private int get_screenWidth() { }

	private RenderTextureFormat get_sourceFormat() { }

	[CompilerGenerated]
	private bool get_stereoActive() { }

	[CompilerGenerated]
	private StereoRenderingMode get_stereoRenderingMode() { }

	public TemporalFilterSettings get_temporalFilterSettings() { }

	[CompilerGenerated]
	private int get_width() { }

	[CompilerGenerated]
	private int get_xrActiveEye() { }

	public float GetAoBias() { }

	public Color GetAoColor() { }

	public float GetAoDistanceFalloff() { }

	public float GetAoIntensity() { }

	public float GetAoMaxDistance() { }

	public float GetAoMaxRadiusPixels() { }

	public float GetAoMultiBounceInfluence() { }

	public float GetAoOffscreenSamplesContribution() { }

	public PerPixelNormals GetAoPerPixelNormals() { }

	public float GetAoRadius() { }

	public float GetBlurSharpness() { }

	public BlurType GetBlurType() { }

	public float GetColorBleedingAlbedoMultiplier() { }

	public float GetColorBleedingBrightnessMask() { }

	public Vector2 GetColorBleedingBrightnessMaskRange() { }

	public float GetColorBleedingSaturation() { }

	public Preset GetCurrentPreset() { }

	public DebugMode GetDebugMode() { }

	private RenderTextureDescriptor GetDefaultDescriptor(int depthBufferBits = 0, RenderTextureFormat colorFormat = 7, RenderTextureReadWrite readWrite = 0) { }

	public Deinterleaving GetDeinterleaving() { }

	public NoiseType GetNoiseType() { }

	public PipelineStage GetPipelineStage() { }

	public Quality GetQuality() { }

	public Resolution GetResolution() { }

	private RenderTexture GetScreenSpaceRT(int depthBufferBits = 0, RenderTextureFormat colorFormat = 7, RenderTextureReadWrite readWrite = 0, FilterMode filter = 1, int widthOverride = 0, int heightOverride = 0) { }

	private void GetScreenSpaceTemporaryRT(CommandBuffer cmd, int nameID, int depthBufferBits = 0, RenderTextureFormat colorFormat = 7, RenderTextureReadWrite readWrite = 0, FilterMode filter = 1, int widthOverride = 0, int heightOverride = 0) { }

	public VarianceClipping GetTemporalFilterVarianceClipping() { }

	private void Initialize() { }

	public bool IsColorBleedingEnabled() { }

	public bool IsTemporalFilterEnabled() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPostRender() { }

	private void OnPreRender() { }

	private void OnValidate() { }

	private void ReleaseHistoryBuffers() { }

	private void ReleaseTemporaryRT(CommandBuffer cmd, int nameID) { }

	[CompilerGenerated]
	private void set_aoHeight(int value) { }

	[CompilerGenerated]
	private void set_aoHistoryBuffer(RenderTexture value) { }

	public void set_aoSettings(AOSettings value) { }

	[CompilerGenerated]
	private void set_aoWidth(int value) { }

	public void set_blurSettings(BlurSettings value) { }

	[CompilerGenerated]
	private void set_cmdBuffer(CommandBuffer value) { }

	[CompilerGenerated]
	private void set_colorBleedingHistoryBuffer(RenderTexture value) { }

	public void set_colorBleedingSettings(ColorBleedingSettings value) { }

	[CompilerGenerated]
	private void set_deinterleavedAoHeight(int value) { }

	[CompilerGenerated]
	private void set_deinterleavedAoWidth(int value) { }

	[CompilerGenerated]
	private void set_frameCount(int value) { }

	public void set_generalSettings(GeneralSettings value) { }

	[CompilerGenerated]
	private void set_hbaoCamera(Camera value) { }

	[CompilerGenerated]
	private void set_height(int value) { }

	private void set_isCommandBufferDirty(bool value) { }

	[CompilerGenerated]
	private void set_material(Material value) { }

	[CompilerGenerated]
	private void set_motionVectorsSupported(bool value) { }

	[CompilerGenerated]
	private void set_noiseTex(Texture2D value) { }

	public void set_presets(Presets value) { }

	[CompilerGenerated]
	private void set_reinterleavedAoHeight(int value) { }

	[CompilerGenerated]
	private void set_reinterleavedAoWidth(int value) { }

	[CompilerGenerated]
	private void set_screenHeight(int value) { }

	[CompilerGenerated]
	private void set_screenWidth(int value) { }

	[CompilerGenerated]
	private void set_stereoActive(bool value) { }

	[CompilerGenerated]
	private void set_stereoRenderingMode(StereoRenderingMode value) { }

	public void set_temporalFilterSettings(TemporalFilterSettings value) { }

	[CompilerGenerated]
	private void set_width(int value) { }

	[CompilerGenerated]
	private void set_xrActiveEye(int value) { }

	public void SetAoBias(float bias) { }

	public void SetAoColor(Color color) { }

	public void SetAoDistanceFalloff(float distanceFalloff) { }

	public void SetAoIntensity(float intensity) { }

	public void SetAoMaxDistance(float maxDistance) { }

	public void SetAoMaxRadiusPixels(float maxRadiusPixels) { }

	public void SetAoMultiBounceInfluence(float multiBounceInfluence) { }

	public void SetAoOffscreenSamplesContribution(float contribution) { }

	public void SetAoPerPixelNormals(PerPixelNormals perPixelNormals) { }

	public void SetAoRadius(float radius) { }

	public void SetBlurSharpness(float sharpness) { }

	public void SetBlurType(BlurType blurType) { }

	public void SetColorBleedingAlbedoMultiplier(float albedoMultiplier) { }

	public void SetColorBleedingBrightnessMask(float brightnessMask) { }

	public void SetColorBleedingBrightnessMaskRange(Vector2 brightnessMaskRange) { }

	public void SetColorBleedingSaturation(float saturation) { }

	public void SetDebugMode(DebugMode debugMode) { }

	public void SetDeinterleaving(Deinterleaving deinterleaving) { }

	public void SetNoiseType(NoiseType noiseType) { }

	public void SetPipelineStage(PipelineStage pipelineStage) { }

	public void SetQuality(Quality quality) { }

	public void SetResolution(Resolution resolution) { }

	public void SetTemporalFilterVarianceClipping(VarianceClipping varianceClipping) { }

	private void TemporalFilter(CommandBuffer cmd) { }

	private static float ToGammaSpace(float v) { }

	private static Vector2 ToGammaSpace(Vector2 v) { }

	private void UpdateMaterialProperties() { }

	private void UpdateShaderKeywords() { }

	public bool UseMultiBounce() { }

}

