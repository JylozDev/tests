namespace HorizonBasedAmbientOcclusion.Universal;

public class HBAORendererFeature : ScriptableRendererFeature
{
	private class HBAORenderPass : ScriptableRenderPass
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__113_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal void <RecordRenderGraph>b__113_0(PassData data, UnsafeGraphContext context) { }

		}

		private class CameraHistoryBuffers
		{
			[CompilerGenerated]
			private Camera <camera>k__BackingField; //Field offset: 0x10
			[CompilerGenerated]
			private BufferedRTHandleSystem <historyRTSystem>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private int <frameCount>k__BackingField; //Field offset: 0x20
			[CompilerGenerated]
			private int <lastRenderedFrame>k__BackingField; //Field offset: 0x24

			public Camera camera
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public int frameCount
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public BufferedRTHandleSystem historyRTSystem
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public int lastRenderedFrame
			{
				[CompilerGenerated]
				 get { } //Length: 4
				[CompilerGenerated]
				 set { } //Length: 4
			}

			public CameraHistoryBuffers() { }

			[CompilerGenerated]
			public Camera get_camera() { }

			[CompilerGenerated]
			public int get_frameCount() { }

			[CompilerGenerated]
			public BufferedRTHandleSystem get_historyRTSystem() { }

			[CompilerGenerated]
			public int get_lastRenderedFrame() { }

			[CompilerGenerated]
			public void set_camera(Camera value) { }

			[CompilerGenerated]
			public void set_frameCount(int value) { }

			[CompilerGenerated]
			public void set_historyRTSystem(BufferedRTHandleSystem value) { }

			[CompilerGenerated]
			public void set_lastRenderedFrame(int value) { }

		}

		private enum HistoryBufferType : int
		{
			AmbientOcclusion = 0,
			ColorBleeding = 1,
		}

		private static class MersenneTwister
		{
			public static Single[] Numbers; //Field offset: 0x0

			private static MersenneTwister() { }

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
			public const int Debug_ViewNormals = 10; //Field offset: 0x0

		}

		private class PassData
		{
			[CompilerGenerated]
			private Material <Material>k__BackingField; //Field offset: 0x10
			[CompilerGenerated]
			private RenderTextureDescriptor <TargetDescriptor>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private RenderTextureDescriptor <AOTextureDescriptor>k__BackingField; //Field offset: 0x4C
			[CompilerGenerated]
			private TextureHandle <CameraDepthTexture>k__BackingField; //Field offset: 0x80
			[CompilerGenerated]
			private TextureHandle <SourceTexture>k__BackingField; //Field offset: 0x90
			[CompilerGenerated]
			private TextureHandle <AOTexture>k__BackingField; //Field offset: 0xA0
			[CompilerGenerated]
			private TextureHandle <TempTexture>k__BackingField; //Field offset: 0xB0
			[CompilerGenerated]
			private TextureHandle <DestinationTexture>k__BackingField; //Field offset: 0xC0
			[CompilerGenerated]
			private CameraHistoryBuffers <HistoryBuffers>k__BackingField; //Field offset: 0xD0
			[CompilerGenerated]
			private RenderTargetIdentifier[] <TemporalFilterRenderTargets>k__BackingField; //Field offset: 0xD8
			[CompilerGenerated]
			private Mesh <FullscreenTriangle>k__BackingField; //Field offset: 0xE0
			[CompilerGenerated]
			private MaterialPropertyBlock <MaterialProperties>k__BackingField; //Field offset: 0xE8
			[CompilerGenerated]
			private bool <UseLitAO>k__BackingField; //Field offset: 0xF0
			[CompilerGenerated]
			private bool <UseColorBleeding>k__BackingField; //Field offset: 0xF1
			[CompilerGenerated]
			private bool <UseBlur>k__BackingField; //Field offset: 0xF2
			[CompilerGenerated]
			private bool <UseTemporalFilter>k__BackingField; //Field offset: 0xF3
			[CompilerGenerated]
			private float <DirectLightingStrength>k__BackingField; //Field offset: 0xF4
			[CompilerGenerated]
			private bool <ShowDebug>k__BackingField; //Field offset: 0xF8
			[CompilerGenerated]
			private bool <ShowViewNormals>k__BackingField; //Field offset: 0xF9
			[CompilerGenerated]
			private bool <RenderingInSceneView>k__BackingField; //Field offset: 0xFA

			public TextureHandle AOTexture
			{
				[CompilerGenerated]
				 get { } //Length: 14
				[CompilerGenerated]
				 set { } //Length: 11
			}

			public RenderTextureDescriptor AOTextureDescriptor
			{
				[CompilerGenerated]
				 get { } //Length: 33
				[CompilerGenerated]
				 set { } //Length: 30
			}

			public TextureHandle CameraDepthTexture
			{
				[CompilerGenerated]
				 get { } //Length: 14
				[CompilerGenerated]
				 set { } //Length: 11
			}

			public TextureHandle DestinationTexture
			{
				[CompilerGenerated]
				 get { } //Length: 14
				[CompilerGenerated]
				 set { } //Length: 11
			}

			public float DirectLightingStrength
			{
				[CompilerGenerated]
				 get { } //Length: 9
				[CompilerGenerated]
				 set { } //Length: 9
			}

			public Mesh FullscreenTriangle
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 19
			}

			public CameraHistoryBuffers HistoryBuffers
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 19
			}

			public Material Material
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public MaterialPropertyBlock MaterialProperties
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 19
			}

			public bool RenderingInSceneView
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 7
			}

			public bool ShowDebug
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 7
			}

			public bool ShowViewNormals
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 7
			}

			public TextureHandle SourceTexture
			{
				[CompilerGenerated]
				 get { } //Length: 14
				[CompilerGenerated]
				 set { } //Length: 11
			}

			public RenderTextureDescriptor TargetDescriptor
			{
				[CompilerGenerated]
				 get { } //Length: 33
				[CompilerGenerated]
				 set { } //Length: 30
			}

			public RenderTargetIdentifier[] TemporalFilterRenderTargets
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 19
			}

			public TextureHandle TempTexture
			{
				[CompilerGenerated]
				 get { } //Length: 14
				[CompilerGenerated]
				 set { } //Length: 11
			}

			public bool UseBlur
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 7
			}

			public bool UseColorBleeding
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 7
			}

			public bool UseLitAO
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 7
			}

			public bool UseTemporalFilter
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 7
			}

			public PassData() { }

			[CompilerGenerated]
			public TextureHandle get_AOTexture() { }

			[CompilerGenerated]
			public RenderTextureDescriptor get_AOTextureDescriptor() { }

			[CompilerGenerated]
			public TextureHandle get_CameraDepthTexture() { }

			[CompilerGenerated]
			public TextureHandle get_DestinationTexture() { }

			[CompilerGenerated]
			public float get_DirectLightingStrength() { }

			[CompilerGenerated]
			public Mesh get_FullscreenTriangle() { }

			[CompilerGenerated]
			public CameraHistoryBuffers get_HistoryBuffers() { }

			[CompilerGenerated]
			public Material get_Material() { }

			[CompilerGenerated]
			public MaterialPropertyBlock get_MaterialProperties() { }

			[CompilerGenerated]
			public bool get_RenderingInSceneView() { }

			[CompilerGenerated]
			public bool get_ShowDebug() { }

			[CompilerGenerated]
			public bool get_ShowViewNormals() { }

			[CompilerGenerated]
			public TextureHandle get_SourceTexture() { }

			[CompilerGenerated]
			public RenderTextureDescriptor get_TargetDescriptor() { }

			[CompilerGenerated]
			public RenderTargetIdentifier[] get_TemporalFilterRenderTargets() { }

			[CompilerGenerated]
			public TextureHandle get_TempTexture() { }

			[CompilerGenerated]
			public bool get_UseBlur() { }

			[CompilerGenerated]
			public bool get_UseColorBleeding() { }

			[CompilerGenerated]
			public bool get_UseLitAO() { }

			[CompilerGenerated]
			public bool get_UseTemporalFilter() { }

			[CompilerGenerated]
			public void set_AOTexture(TextureHandle value) { }

			[CompilerGenerated]
			public void set_AOTextureDescriptor(RenderTextureDescriptor value) { }

			[CompilerGenerated]
			public void set_CameraDepthTexture(TextureHandle value) { }

			[CompilerGenerated]
			public void set_DestinationTexture(TextureHandle value) { }

			[CompilerGenerated]
			public void set_DirectLightingStrength(float value) { }

			[CompilerGenerated]
			public void set_FullscreenTriangle(Mesh value) { }

			[CompilerGenerated]
			public void set_HistoryBuffers(CameraHistoryBuffers value) { }

			[CompilerGenerated]
			public void set_Material(Material value) { }

			[CompilerGenerated]
			public void set_MaterialProperties(MaterialPropertyBlock value) { }

			[CompilerGenerated]
			public void set_RenderingInSceneView(bool value) { }

			[CompilerGenerated]
			public void set_ShowDebug(bool value) { }

			[CompilerGenerated]
			public void set_ShowViewNormals(bool value) { }

			[CompilerGenerated]
			public void set_SourceTexture(TextureHandle value) { }

			[CompilerGenerated]
			public void set_TargetDescriptor(RenderTextureDescriptor value) { }

			[CompilerGenerated]
			public void set_TemporalFilterRenderTargets(RenderTargetIdentifier[] value) { }

			[CompilerGenerated]
			public void set_TempTexture(TextureHandle value) { }

			[CompilerGenerated]
			public void set_UseBlur(bool value) { }

			[CompilerGenerated]
			public void set_UseColorBleeding(bool value) { }

			[CompilerGenerated]
			public void set_UseLitAO(bool value) { }

			[CompilerGenerated]
			public void set_UseTemporalFilter(bool value) { }

		}

		private static class ShaderProperties
		{
			public static int mainTex; //Field offset: 0x0
			public static int inputTex; //Field offset: 0x4
			public static int hbaoTex; //Field offset: 0x8
			public static int tempTex; //Field offset: 0xC
			public static int tempTex2; //Field offset: 0x10
			public static int noiseTex; //Field offset: 0x14
			public static int depthTex; //Field offset: 0x18
			public static int normalsTex; //Field offset: 0x1C
			public static int ssaoTex; //Field offset: 0x20
			public static Int32[] depthSliceTex; //Field offset: 0x28
			public static Int32[] normalsSliceTex; //Field offset: 0x30
			public static Int32[] aoSliceTex; //Field offset: 0x38
			public static Int32[] deinterleaveOffset; //Field offset: 0x40
			public static int atlasOffset; //Field offset: 0x48
			public static int jitter; //Field offset: 0x4C
			public static int uvTransform; //Field offset: 0x50
			public static int inputTexelSize; //Field offset: 0x54
			public static int aoTexelSize; //Field offset: 0x58
			public static int deinterleavedAOTexelSize; //Field offset: 0x5C
			public static int reinterleavedAOTexelSize; //Field offset: 0x60
			public static int uvToView; //Field offset: 0x64
			public static int targetScale; //Field offset: 0x68
			public static int radius; //Field offset: 0x6C
			public static int maxRadiusPixels; //Field offset: 0x70
			public static int negInvRadius2; //Field offset: 0x74
			public static int angleBias; //Field offset: 0x78
			public static int aoMultiplier; //Field offset: 0x7C
			public static int intensity; //Field offset: 0x80
			public static int multiBounceInfluence; //Field offset: 0x84
			public static int offscreenSamplesContrib; //Field offset: 0x88
			public static int maxDistance; //Field offset: 0x8C
			public static int distanceFalloff; //Field offset: 0x90
			public static int baseColor; //Field offset: 0x94
			public static int colorBleedSaturation; //Field offset: 0x98
			public static int albedoMultiplier; //Field offset: 0x9C
			public static int colorBleedBrightnessMask; //Field offset: 0xA0
			public static int colorBleedBrightnessMaskRange; //Field offset: 0xA4
			public static int blurDeltaUV; //Field offset: 0xA8
			public static int blurSharpness; //Field offset: 0xAC
			public static int temporalParams; //Field offset: 0xB0
			public static int historyBufferRTHandleScale; //Field offset: 0xB4
			public static int cameraDepthTexture; //Field offset: 0xB8
			public static int screenSpaceOcclusionTexture; //Field offset: 0xBC
			public static int screenSpaceOcclusionParam; //Field offset: 0xC0
			public static GlobalKeyword screenSpaceOcclusionKeyword; //Field offset: 0xC4

			private static ShaderProperties() { }

			public static string GetBlurRadiusKeyword(BlurType blurType) { }

			public static string GetColorBleedingKeyword(bool colorBleedingEnabled, bool litAoModeEnabled) { }

			public static string GetDebugKeyword(DebugMode debugMode) { }

			public static string GetDeinterleavingKeyword(Deinterleaving deinterleaving) { }

			public static string GetModeKeyword(Mode mode) { }

			public static string GetMultibounceKeyword(bool useMultiBounce, bool litAoModeEnabled) { }

			public static string GetNoiseKeyword(NoiseType noiseType) { }

			public static string GetOffscreenSamplesContributionKeyword(float offscreenSamplesContribution) { }

			public static string GetOrthographicProjectionKeyword(bool orthographic) { }

			public static string GetPerPixelNormalsKeyword(PerPixelNormals perPixelNormals) { }

			public static string GetQualityKeyword(Quality quality) { }

			public static string GetVarianceClippingKeyword(VarianceClipping varianceClipping) { }

		}

		private static readonly Vector2[] s_jitter; //Field offset: 0x0
		private static readonly Single[] s_temporalRotations; //Field offset: 0x8
		private static readonly Single[] s_temporalOffsets; //Field offset: 0x10
		public HBAO hbao; //Field offset: 0x60
		[CompilerGenerated]
		private Material <material>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		private RenderTargetIdentifier <source>k__BackingField; //Field offset: 0x70
		[CompilerGenerated]
		private CameraData <cameraData>k__BackingField; //Field offset: 0x98
		[CompilerGenerated]
		private RenderTextureDescriptor <sourceDesc>k__BackingField; //Field offset: 0xA0
		[CompilerGenerated]
		private RenderTextureDescriptor <aoDesc>k__BackingField; //Field offset: 0xD4
		[CompilerGenerated]
		private RenderTextureDescriptor <deinterleavedDepthDesc>k__BackingField; //Field offset: 0x108
		[CompilerGenerated]
		private RenderTextureDescriptor <deinterleavedNormalsDesc>k__BackingField; //Field offset: 0x13C
		[CompilerGenerated]
		private RenderTextureDescriptor <deinterleavedAoDesc>k__BackingField; //Field offset: 0x170
		[CompilerGenerated]
		private RenderTextureDescriptor <reinterleavedAoDesc>k__BackingField; //Field offset: 0x1A4
		[CompilerGenerated]
		private RenderTextureDescriptor <ssaoDesc>k__BackingField; //Field offset: 0x1D8
		[CompilerGenerated]
		private RenderTextureFormat <colorFormat>k__BackingField; //Field offset: 0x20C
		[CompilerGenerated]
		private RenderTextureFormat <ssaoFormat>k__BackingField; //Field offset: 0x210
		[CompilerGenerated]
		private GraphicsFormat <graphicsColorFormat>k__BackingField; //Field offset: 0x214
		[CompilerGenerated]
		private GraphicsFormat <graphicsDepthFormat>k__BackingField; //Field offset: 0x218
		[CompilerGenerated]
		private GraphicsFormat <graphicsNormalsFormat>k__BackingField; //Field offset: 0x21C
		[CompilerGenerated]
		private RenderTextureFormat <depthFormat>k__BackingField; //Field offset: 0x220
		[CompilerGenerated]
		private RenderTextureFormat <normalsFormat>k__BackingField; //Field offset: 0x224
		[CompilerGenerated]
		private bool <motionVectorsSupported>k__BackingField; //Field offset: 0x228
		[CompilerGenerated]
		private Texture2D <noiseTex>k__BackingField; //Field offset: 0x230
		private Mesh m_FullscreenTriangle; //Field offset: 0x238
		private MaterialPropertyBlock m_MaterialPropertyBlock; //Field offset: 0x240
		private Nullable<Resolution> m_PreviousResolution; //Field offset: 0x248
		private Nullable<NoiseType> m_PreviousNoiseType; //Field offset: 0x250
		private bool m_PreviousColorBleedingEnabled; //Field offset: 0x258
		private StereoRenderingMode m_PrevStereoRenderingMode; //Field offset: 0x25C
		private String[] m_ShaderKeywords; //Field offset: 0x260
		private RenderTargetIdentifier[] m_RtsDepth; //Field offset: 0x268
		private RenderTargetIdentifier[] m_RtsNormals; //Field offset: 0x270
		private RenderTargetIdentifier[] m_RtsTemporalFilter; //Field offset: 0x278
		private List<CameraHistoryBuffers> m_CameraHistoryBuffers; //Field offset: 0x280
		private Vector4[] m_UVToViewPerEye; //Field offset: 0x288
		private Single[] m_RadiusPerEye; //Field offset: 0x290
		private ProfilingSampler m_ProfilingSampler; //Field offset: 0x298

		private RenderTextureDescriptor aoDesc
		{
			[CompilerGenerated]
			private get { } //Length: 45
			[CompilerGenerated]
			private set { } //Length: 42
		}

		private CameraData cameraData
		{
			[CompilerGenerated]
			private get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 21
		}

		private RenderTextureFormat colorFormat
		{
			[CompilerGenerated]
			private get { } //Length: 7
			[CompilerGenerated]
			private set { } //Length: 7
		}

		private RenderTextureDescriptor deinterleavedAoDesc
		{
			[CompilerGenerated]
			private get { } //Length: 45
			[CompilerGenerated]
			private set { } //Length: 42
		}

		private RenderTextureDescriptor deinterleavedDepthDesc
		{
			[CompilerGenerated]
			private get { } //Length: 45
			[CompilerGenerated]
			private set { } //Length: 42
		}

		private RenderTextureDescriptor deinterleavedNormalsDesc
		{
			[CompilerGenerated]
			private get { } //Length: 45
			[CompilerGenerated]
			private set { } //Length: 42
		}

		private RenderTextureFormat depthFormat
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

		private GraphicsFormat graphicsColorFormat
		{
			[CompilerGenerated]
			private get { } //Length: 7
			[CompilerGenerated]
			private set { } //Length: 7
		}

		private GraphicsFormat graphicsDepthFormat
		{
			[CompilerGenerated]
			private get { } //Length: 7
			[CompilerGenerated]
			private set { } //Length: 7
		}

		private GraphicsFormat graphicsNormalsFormat
		{
			[CompilerGenerated]
			private get { } //Length: 7
			[CompilerGenerated]
			private set { } //Length: 7
		}

		private static bool isLinearColorSpace
		{
			private get { } //Length: 22
		}

		private Material material
		{
			[CompilerGenerated]
			private get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		private MaterialPropertyBlock materialPropertyBlock
		{
			private get { } //Length: 117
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

		private RenderTextureFormat normalsFormat
		{
			[CompilerGenerated]
			private get { } //Length: 7
			[CompilerGenerated]
			private set { } //Length: 7
		}

		private RenderTextureDescriptor reinterleavedAoDesc
		{
			[CompilerGenerated]
			private get { } //Length: 45
			[CompilerGenerated]
			private set { } //Length: 42
		}

		private bool renderingInSceneView
		{
			private get { } //Length: 59
		}

		private RenderTargetIdentifier source
		{
			[CompilerGenerated]
			private get { } //Length: 35
			[CompilerGenerated]
			private set { } //Length: 32
		}

		private RenderTextureDescriptor sourceDesc
		{
			[CompilerGenerated]
			private get { } //Length: 45
			[CompilerGenerated]
			private set { } //Length: 42
		}

		private RenderTextureDescriptor ssaoDesc
		{
			[CompilerGenerated]
			private get { } //Length: 45
			[CompilerGenerated]
			private set { } //Length: 42
		}

		private RenderTextureFormat ssaoFormat
		{
			[CompilerGenerated]
			private get { } //Length: 7
			[CompilerGenerated]
			private set { } //Length: 7
		}

		private static HBAORenderPass() { }

		public HBAORenderPass() { }

		private Vector2 AdjustBrightnessMaskToGammaSpace(Vector2 v) { }

		private void AllocCameraHistoryBuffers(ref CameraHistoryBuffers buffers) { }

		private void AllocCameraHistoryBuffersRG(UniversalCameraData cameraData, ref CameraHistoryBuffers buffers) { }

		private void AO(CommandBuffer cmd) { }

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier destination, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties) { }

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, Mesh fullscreenTriangle, int passIndex = 0) { }

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Rect viewportRect, Material material, Mesh fullscreenTriangle, int passIndex = 0) { }

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier[] destinations, Material material, Mesh fullscreenTriangle, int passIndex = 0) { }

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier destination, Rect viewportRect, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties) { }

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier[] destinations, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties) { }

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier[] destinations, Rect viewportRect, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties) { }

		private static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier[] destinations, Rect viewportRect, Material material, Mesh fullscreenTriangle, int passIndex = 0) { }

		private static void BlitFullscreenTriangleWithClear(CommandBuffer cmd, RenderTexture source, RenderTargetIdentifier destination, Material material, Color clearColor, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties) { }

		private static void BlitFullscreenTriangleWithClear(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, Color clearColor, Mesh fullscreenTriangle, int passIndex = 0) { }

		private void Blur(CommandBuffer cmd) { }

		private void CheckParameters() { }

		public void Cleanup() { }

		private void Composite(CommandBuffer cmd) { }

		[Obsolete]
		public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

		private void CopySource(CommandBuffer cmd) { }

		private void CreateNoiseTexture() { }

		private void DeinterleavedAO(CommandBuffer cmd) { }

		[Obsolete]
		public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

		private static void ExecutePass(PassData data, UnsafeGraphContext rgContext) { }

		private void FetchRenderParameters(RenderTextureDescriptor cameraTextureDesc) { }

		private void FetchVolumeComponent() { }

		public void FillSupportedRenderTextureFormats() { }

		public virtual void FrameCleanup(CommandBuffer cmd) { }

		[CompilerGenerated]
		private RenderTextureDescriptor get_aoDesc() { }

		[CompilerGenerated]
		private CameraData get_cameraData() { }

		[CompilerGenerated]
		private RenderTextureFormat get_colorFormat() { }

		[CompilerGenerated]
		private RenderTextureDescriptor get_deinterleavedAoDesc() { }

		[CompilerGenerated]
		private RenderTextureDescriptor get_deinterleavedDepthDesc() { }

		[CompilerGenerated]
		private RenderTextureDescriptor get_deinterleavedNormalsDesc() { }

		[CompilerGenerated]
		private RenderTextureFormat get_depthFormat() { }

		private Mesh get_fullscreenTriangle() { }

		[CompilerGenerated]
		private GraphicsFormat get_graphicsColorFormat() { }

		[CompilerGenerated]
		private GraphicsFormat get_graphicsDepthFormat() { }

		[CompilerGenerated]
		private GraphicsFormat get_graphicsNormalsFormat() { }

		private static bool get_isLinearColorSpace() { }

		[CompilerGenerated]
		private Material get_material() { }

		private MaterialPropertyBlock get_materialPropertyBlock() { }

		[CompilerGenerated]
		private bool get_motionVectorsSupported() { }

		[CompilerGenerated]
		private Texture2D get_noiseTex() { }

		[CompilerGenerated]
		private RenderTextureFormat get_normalsFormat() { }

		[CompilerGenerated]
		private RenderTextureDescriptor get_reinterleavedAoDesc() { }

		private bool get_renderingInSceneView() { }

		[CompilerGenerated]
		private RenderTargetIdentifier get_source() { }

		[CompilerGenerated]
		private RenderTextureDescriptor get_sourceDesc() { }

		[CompilerGenerated]
		private RenderTextureDescriptor get_ssaoDesc() { }

		[CompilerGenerated]
		private RenderTextureFormat get_ssaoFormat() { }

		private CameraHistoryBuffers GetCurrentCameraHistoryBuffers() { }

		private CameraHistoryBuffers GetCurrentCameraHistoryBuffersRG(UniversalCameraData cameraData) { }

		private RenderTextureDescriptor GetStereoCompatibleDescriptor(int width, int height, RenderTextureFormat format = 7, int depthBufferBits = 0, RenderTextureReadWrite readWrite = 0) { }

		private RTHandle HistoryBufferAllocator(RTHandleSystem rtHandleSystem, int frameIndex) { }

		[Obsolete]
		public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

		public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

		private void ReleaseCameraHistoryBuffers(ref CameraHistoryBuffers buffers) { }

		[CompilerGenerated]
		private void set_aoDesc(RenderTextureDescriptor value) { }

		[CompilerGenerated]
		private void set_cameraData(CameraData value) { }

		[CompilerGenerated]
		private void set_colorFormat(RenderTextureFormat value) { }

		[CompilerGenerated]
		private void set_deinterleavedAoDesc(RenderTextureDescriptor value) { }

		[CompilerGenerated]
		private void set_deinterleavedDepthDesc(RenderTextureDescriptor value) { }

		[CompilerGenerated]
		private void set_deinterleavedNormalsDesc(RenderTextureDescriptor value) { }

		[CompilerGenerated]
		private void set_depthFormat(RenderTextureFormat value) { }

		[CompilerGenerated]
		private void set_graphicsColorFormat(GraphicsFormat value) { }

		[CompilerGenerated]
		private void set_graphicsDepthFormat(GraphicsFormat value) { }

		[CompilerGenerated]
		private void set_graphicsNormalsFormat(GraphicsFormat value) { }

		[CompilerGenerated]
		private void set_material(Material value) { }

		[CompilerGenerated]
		private void set_motionVectorsSupported(bool value) { }

		[CompilerGenerated]
		private void set_noiseTex(Texture2D value) { }

		[CompilerGenerated]
		private void set_normalsFormat(RenderTextureFormat value) { }

		[CompilerGenerated]
		private void set_reinterleavedAoDesc(RenderTextureDescriptor value) { }

		[CompilerGenerated]
		private void set_source(RenderTargetIdentifier value) { }

		[CompilerGenerated]
		private void set_sourceDesc(RenderTextureDescriptor value) { }

		[CompilerGenerated]
		private void set_ssaoDesc(RenderTextureDescriptor value) { }

		[CompilerGenerated]
		private void set_ssaoFormat(RenderTextureFormat value) { }

		public void Setup(Shader shader, ScriptableRenderer renderer, RenderingData renderingData) { }

		private void TemporalFilter(CommandBuffer cmd, CameraHistoryBuffers buffers) { }

		private float ToGammaSpace(float v) { }

		private Vector2 ToGammaSpace(Vector2 v) { }

		private void UpdateMaterialProperties() { }

		private void UpdateMaterialPropertiesRG(UniversalCameraData cameraData) { }

		private void UpdateShaderKeywords() { }

		private void UpdateShaderKeywordsRG(UniversalCameraData cameraData) { }

	}

	[HideInInspector]
	[SerializeField]
	private Shader shader; //Field offset: 0x20
	private HBAORenderPass m_HBAORenderPass; //Field offset: 0x28

	public HBAORendererFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	private void OnDisable() { }

}

