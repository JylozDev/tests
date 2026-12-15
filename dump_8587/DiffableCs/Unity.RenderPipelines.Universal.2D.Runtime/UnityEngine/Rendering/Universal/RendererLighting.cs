namespace UnityEngine.Rendering.Universal;

[Extension]
internal static class RendererLighting
{
	private static readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x0
	private static readonly ShaderTagId k_NormalsRenderingPassName; //Field offset: 0x8
	public static readonly Color k_NormalClearColor; //Field offset: 0xC
	private static readonly string k_UsePointLightCookiesKeyword; //Field offset: 0x20
	private static readonly string k_LightQualityFastKeyword; //Field offset: 0x28
	private static readonly string k_UseNormalMap; //Field offset: 0x30
	private static readonly string k_UseShadowMap; //Field offset: 0x38
	private static readonly string k_UseAdditiveBlendingKeyword; //Field offset: 0x40
	private static readonly string k_UseVolumetric; //Field offset: 0x48
	private static readonly String[] k_UseBlendStyleKeywords; //Field offset: 0x50
	private static readonly Int32[] k_BlendFactorsPropIDs; //Field offset: 0x58
	private static readonly Int32[] k_MaskFilterPropIDs; //Field offset: 0x60
	private static readonly Int32[] k_InvertedFilterPropIDs; //Field offset: 0x68
	public static readonly String[] k_ShapeLightTextureIDs; //Field offset: 0x70
	private static GraphicsFormat s_RenderTextureFormatToUse; //Field offset: 0x78
	private static bool s_HasSetupRenderTextureFormatToUse; //Field offset: 0x7C
	private static readonly int k_SrcBlendID; //Field offset: 0x80
	private static readonly int k_DstBlendID; //Field offset: 0x84
	private static readonly int k_CookieTexID; //Field offset: 0x88
	private static readonly int k_PointLightCookieTexID; //Field offset: 0x8C
	private static readonly int k_L2DInvMatrix; //Field offset: 0x90
	private static readonly int k_L2DColor; //Field offset: 0x94
	private static readonly int k_L2DPosition; //Field offset: 0x98
	private static readonly int k_L2DFalloffIntensity; //Field offset: 0x9C
	private static readonly int k_L2DFalloffDistance; //Field offset: 0xA0
	private static readonly int k_L2DOuterAngle; //Field offset: 0xA4
	private static readonly int k_L2DInnerAngle; //Field offset: 0xA8
	private static readonly int k_L2DInnerRadiusMult; //Field offset: 0xAC
	private static readonly int k_L2DVolumeOpacity; //Field offset: 0xB0
	private static readonly int k_L2DShadowIntensity; //Field offset: 0xB4
	private static readonly int k_L2DLightType; //Field offset: 0xB8
	internal static LightBatch lightBatch; //Field offset: 0xC0

	private static RendererLighting() { }

	internal static bool CanCastShadows(Light2D light, int layerToRender) { }

	internal static bool CanCastVolumetricShadows(Light2D light, int endLayerValue) { }

	private static Material CreateLightMaterial(Renderer2DData rendererData, Light2D light, bool isVolume, bool useShadows) { }

	internal static void DisableAllKeywords(IRasterCommandBuffer cmd) { }

	internal static void EnableBlendStyle(IRasterCommandBuffer cmd, int blendStyleIndex, bool enabled) { }

	[Extension]
	internal static short GetCameraSortingLayerBoundsIndex(Renderer2DData rendererData) { }

	[Extension]
	internal static Material GetLightMaterial(Renderer2DData rendererData, Light2D light, bool isVolume, bool useShadows) { }

	private static uint GetLightMaterialIndex(Light2D light, bool isVolume, bool useShadows) { }

	private static float GetNormalizedAngle(float angle) { }

	private static float GetNormalizedInnerRadius(Light2D light) { }

	internal static GraphicsFormat GetRenderTextureFormat() { }

	private static void GetScaledLightInvMatrix(Light2D light, out Matrix4x4 retMatrix) { }

	internal static void GetTransparencySortingMode(Renderer2DData rendererData, Camera camera, ref SortingSettings sortingSettings) { }

	private static void SetBlendModes(Material material, BlendMode src, BlendMode dst) { }

	internal static void SetCookieShaderProperties(Light2D light, MaterialPropertyBlock properties) { }

	internal static void SetLightShaderGlobals(IRasterCommandBuffer cmd, Light2DBlendStyle[] lightBlendStyles, Int32[] blendStyleIndices) { }

	internal static void SetPerLightShaderGlobals(IRasterCommandBuffer cmd, Light2D light, int slot, bool isVolumetric, bool hasShadows, bool batchingSupported) { }

	internal static void SetPerPointLightShaderGlobals(IRasterCommandBuffer cmd, Light2D light, int slot, bool batchingSupported) { }

}

