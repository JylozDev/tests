namespace UnityEngine.Rendering.Universal;

public class ScreenSpaceAmbientOcclusionPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<SSAOPassData, UnsafeGraphContext> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__37_0(SSAOPassData data, UnsafeGraphContext rgContext) { }

	}

	private enum BlurTypes : int
	{
		Bilateral = 0,
		Gaussian = 1,
		Kawase = 2,
	}

	private enum ShaderPasses : int
	{
		AmbientOcclusion = 0,
		BilateralBlurHorizontal = 1,
		BilateralBlurVertical = 2,
		BilateralBlurFinal = 3,
		BilateralAfterOpaque = 4,
		GaussianBlurHorizontal = 5,
		GaussianBlurVertical = 6,
		GaussianAfterOpaque = 7,
		KawaseBlur = 8,
		KawaseAfterOpaque = 9,
	}

	private struct SSAOMaterialParams
	{
		internal bool orthographicCamera; //Field offset: 0x0
		internal bool aoBlueNoise; //Field offset: 0x1
		internal bool aoInterleavedGradient; //Field offset: 0x2
		internal bool sampleCountHigh; //Field offset: 0x3
		internal bool sampleCountMedium; //Field offset: 0x4
		internal bool sampleCountLow; //Field offset: 0x5
		internal bool sourceDepthNormals; //Field offset: 0x6
		internal bool sourceDepthHigh; //Field offset: 0x7
		internal bool sourceDepthMedium; //Field offset: 0x8
		internal bool sourceDepthLow; //Field offset: 0x9
		internal Vector4 ssaoParams; //Field offset: 0xC

		internal SSAOMaterialParams(ref ScreenSpaceAmbientOcclusionSettings settings, bool isOrthographic) { }

		internal bool Equals(ref SSAOMaterialParams other) { }

	}

	private class SSAOPassData
	{
		internal bool afterOpaque; //Field offset: 0x10
		internal BlurQualityOptions BlurQuality; //Field offset: 0x14
		internal Material material; //Field offset: 0x18
		internal float directLightingStrength; //Field offset: 0x20
		internal TextureHandle cameraColor; //Field offset: 0x24
		internal TextureHandle AOTexture; //Field offset: 0x34
		internal TextureHandle finalTexture; //Field offset: 0x44
		internal TextureHandle blurTexture; //Field offset: 0x54
		internal TextureHandle cameraNormalsTexture; //Field offset: 0x64
		internal UniversalCameraData cameraData; //Field offset: 0x78

		public SSAOPassData() { }

	}

	private const string k_SSAOTextureName = "_ScreenSpaceOcclusionTexture"; //Field offset: 0x0
	internal static readonly int s_AmbientOcclusionParamID; //Field offset: 0x0
	private const string k_AmbientOcclusionParamName = "_AmbientOcclusionParam"; //Field offset: 0x0
	private static readonly int s_SSAOParamsID; //Field offset: 0x4
	private static readonly int s_SSAOBlueNoiseParamsID; //Field offset: 0x8
	private static readonly int s_BlueNoiseTextureID; //Field offset: 0xC
	private static readonly int s_SSAOFinalTextureID; //Field offset: 0x10
	private static readonly int s_CameraViewXExtentID; //Field offset: 0x14
	private static readonly int s_CameraViewYExtentID; //Field offset: 0x18
	private static readonly int s_CameraViewZExtentID; //Field offset: 0x1C
	private static readonly int s_ProjectionParams2ID; //Field offset: 0x20
	private static readonly int s_CameraViewProjectionsID; //Field offset: 0x24
	private static readonly int s_CameraViewTopLeftCornerID; //Field offset: 0x28
	private static readonly int s_CameraNormalsTextureID; //Field offset: 0x2C
	private readonly bool m_SupportsR8RenderTextureFormat; //Field offset: 0x60
	private int m_BlueNoiseTextureIndex; //Field offset: 0x64
	private Material m_Material; //Field offset: 0x68
	private Texture2D[] m_BlueNoiseTextures; //Field offset: 0x70
	private Vector4[] m_CameraTopLeftCorner; //Field offset: 0x78
	private Vector4[] m_CameraXExtent; //Field offset: 0x80
	private Vector4[] m_CameraYExtent; //Field offset: 0x88
	private Vector4[] m_CameraZExtent; //Field offset: 0x90
	private BlurTypes m_BlurType; //Field offset: 0x98
	private Matrix4x4[] m_CameraViewProjections; //Field offset: 0xA0
	private ProfilingSampler m_ProfilingSampler; //Field offset: 0xA8
	private RenderTextureDescriptor m_AOPassDescriptor; //Field offset: 0xB0
	private ScreenSpaceAmbientOcclusionSettings m_CurrentSettings; //Field offset: 0xE8
	private SSAOMaterialParams m_SSAOParamsPrev; //Field offset: 0xF0

	private static ScreenSpaceAmbientOcclusionPass() { }

	internal ScreenSpaceAmbientOcclusionPass() { }

	private static Vector4 ComputeScaleBias(in UnsafeGraphContext context, in TextureHandle source, in TextureHandle destination) { }

	private void CreateRenderTextureHandles(RenderGraph renderGraph, UniversalResourceData resourceData, UniversalCameraData cameraData, out TextureHandle aoTexture, out TextureHandle blurTexture, out TextureHandle finalTexture) { }

	public void Dispose() { }

	private void InitSSAOPassData(ref SSAOPassData data) { }

	public virtual void OnCameraCleanup(CommandBuffer cmd) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal bool Setup(ref ScreenSpaceAmbientOcclusionSettings featureSettings, ref ScriptableRenderer renderer, ref Material material, ref Texture2D[] blueNoiseTextures) { }

	private void SetupKeywordsAndParameters(ref ScreenSpaceAmbientOcclusionSettings settings, ref UniversalCameraData cameraData) { }

}

