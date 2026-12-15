namespace ShinySSRR;

public static class ShaderParams
{
	public static int MainTex; //Field offset: 0x0
	public const string SKW_JITTER = "SSR_JITTER"; //Field offset: 0x0
	public const string SKW_NORMALMAP = "SSR_NORMALMAP"; //Field offset: 0x0
	public const string SKW_SCREEN_SPACE_NORMALS = "SSR_SCREEN_SPACE_NORMALS"; //Field offset: 0x0
	public const string SKW_OCCLUSIONMAP = "SSR_OCCLUSIONMAP"; //Field offset: 0x0
	public const string SKW_DENOISE = "SSR_DENOISE"; //Field offset: 0x0
	public const string SKW_SMOOTHNESSMAP = "SSR_SMOOTHNESSMAP"; //Field offset: 0x0
	public const string SKW_REFINE_THICKNESS = "SSR_THICKNESS_FINE"; //Field offset: 0x0
	public const string SKW_BACK_FACES = "SSR_BACK_FACES"; //Field offset: 0x0
	public const string SKW_CUSTOM_SMOOTHNESS_METALLIC_PASS = "SSR_CUSTOM_SMOOTHNESS_METALLIC_PASS"; //Field offset: 0x0
	public const string SKW_SKYBOX = "SSR_SKYBOX"; //Field offset: 0x0
	public const string SKW_SKYBOX_VISIBLE_ONLY = "SSR_SKYBOX_VISIBLE_ONLY"; //Field offset: 0x0
	public const string SKW_LIMIT_BOUNDS = "SSR_LIMIT_BOUNDS"; //Field offset: 0x0
	public const string SKW_DARK_REFLECTIONS = "SSR_DARK_REFLECTIONS"; //Field offset: 0x0
	public const string SKW_METALLIC_BOOST = "SSR_METALLIC_BOOST"; //Field offset: 0x0
	public const string SKW_BLEND_REFLECTIONS = "SSR_BLEND_REFLECTIONS"; //Field offset: 0x0
	public const string DownscaledBackDepthTextureName = "_DownscaledShinyBackDepthRT"; //Field offset: 0x0
	public const string SKW_ORTHO_SUPPORT = "SSR_ORTHO_SUPPORT"; //Field offset: 0x0
	public const string SKW_VIGNETTE_RADIAL = "SSR_VIGNETTE_RADIAL"; //Field offset: 0x0
	public static int NoiseTex; //Field offset: 0x4
	public static int BumpMap; //Field offset: 0x8
	public static int BumpMap_ST; //Field offset: 0xC
	public static int BumpMap_Scale; //Field offset: 0x10
	public static int BaseMap_ST; //Field offset: 0x14
	public static int OcclusionMap; //Field offset: 0x18
	public static int OcclusionStrength; //Field offset: 0x1C
	public static int MetallicGradientTex; //Field offset: 0x20
	public static int SmoothnessGradientTex; //Field offset: 0x24
	public static int SkyboxCubemap; //Field offset: 0x28
	public static int CameraDepthTexture; //Field offset: 0x2C
	public static int CameraNormalsTexture; //Field offset: 0x30
	public static int MotionVectorTexture; //Field offset: 0x34
	public static int CameraGBuffer0; //Field offset: 0x38
	public static int CameraGBuffer1; //Field offset: 0x3C
	public static int CameraGBuffer2; //Field offset: 0x40
	public static int Color; //Field offset: 0x44
	public static int BaseColor; //Field offset: 0x48
	public static int Smoothness; //Field offset: 0x4C
	public static int Reflectivity; //Field offset: 0x50
	public static int SmoothnessMap; //Field offset: 0x54
	public static int MetallicGlossMap; //Field offset: 0x58
	public static int MaterialData; //Field offset: 0x5C
	public static int DistortionData; //Field offset: 0x60
	public static int SSRSettings; //Field offset: 0x64
	public static int SSRSettings2; //Field offset: 0x68
	public static int SSRSettings3; //Field offset: 0x6C
	public static int SSRSettings4; //Field offset: 0x70
	public static int SSRSettings5; //Field offset: 0x74
	public static int SSRSettings6; //Field offset: 0x78
	public static int SSRSettings7; //Field offset: 0x7C
	public static int SSRRayCastDataPacked; //Field offset: 0x80
	public static int SSRBlurStrength; //Field offset: 0x84
	public static int EdgeAwareEnabled; //Field offset: 0x88
	public static int WorldToViewDir; //Field offset: 0x8C
	public static int ViewToWorldDir; //Field offset: 0x90
	public static int CameraViewDir; //Field offset: 0x94
	public static int MinimumBlur; //Field offset: 0x98
	public static int StencilValue; //Field offset: 0x9C
	public static int StencilCompareFunction; //Field offset: 0xA0
	public static int TemporalResponseSpeed; //Field offset: 0xA4
	public static int MinimumThickness; //Field offset: 0xA8
	public static int BoundsMin; //Field offset: 0xAC
	public static int BoundsSize; //Field offset: 0xB0
	public static int DarkReflectionsIntensity; //Field offset: 0xB4
	public static int DebugDepthMultiplier; //Field offset: 0xB8
	public static int MaxBrightness; //Field offset: 0xBC
	public static int ColorTex; //Field offset: 0xC0
	public static int RayCast; //Field offset: 0xC4
	public static int BlurRT; //Field offset: 0xC8
	public static int ReflectionsTex; //Field offset: 0xCC
	public static int ReflectionsOpaqueTex; //Field offset: 0xD0
	public static int NaNBuffer; //Field offset: 0xD4
	public static int PrevResolveNameId; //Field offset: 0xD8
	public static int TempAcum; //Field offset: 0xDC
	public static int DownscaledDepthRT; //Field offset: 0xE0
	public static int DownscaledBackDepthRT; //Field offset: 0xE4

	private static ShaderParams() { }

}

