//Type is in global namespace

public class OnTilePostProcessPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__13_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal TextureHandle destination; //Field offset: 0x20
		internal TextureHandle lutTexture; //Field offset: 0x30
		internal TextureHandle userLutTexture; //Field offset: 0x40
		internal Material material; //Field offset: 0x50
		internal UberShaderPasses shaderPass; //Field offset: 0x58
		internal Vector4 scaleBias; //Field offset: 0x5C
		internal bool useXRVisibilityMesh; //Field offset: 0x6C
		internal XRPass xr; //Field offset: 0x70
		internal int msaaSamples; //Field offset: 0x78

		public PassData() { }

	}

	private static class ShaderConstants
	{
		public static readonly int _Vignette_Params1; //Field offset: 0x0
		public static readonly int _Vignette_Params2; //Field offset: 0x4
		public static readonly int _Vignette_ParamsXR; //Field offset: 0x8
		public static readonly int _Lut_Params; //Field offset: 0xC
		public static readonly int _UserLut_Params; //Field offset: 0x10
		public static readonly int _InternalLut; //Field offset: 0x14
		public static readonly int _UserLut; //Field offset: 0x18

		private static ShaderConstants() { }

	}

	private enum UberShaderPasses : int
	{
		Normal = 0,
		MSAASoftwareResolve = 1,
		TextureRead = 2,
		NormalVisMesh = 3,
		MSAASoftwareResolveVisMesh = 4,
		TextureReadVisMesh = 5,
	}

	private static readonly int s_BlitScaleBias; //Field offset: 0x0
	private const string m_PassName = "On Tile Post Processing"; //Field offset: 0x0
	private const string m_FallbackPassName = "On Tile Post Processing (sampling fallback) "; //Field offset: 0x0
	private static readonly int s_BlitTexture; //Field offset: 0x4
	internal bool m_UseMultisampleShaderResolve; //Field offset: 0x60
	internal bool m_UseTextureReadFallback; //Field offset: 0x61
	private RTHandle m_UserLut; //Field offset: 0x68
	private Material m_OnTileUberMaterial; //Field offset: 0x70
	private int m_DitheringTextureIndex; //Field offset: 0x78
	private PostProcessData m_PostProcessData; //Field offset: 0x80

	private static OnTilePostProcessPass() { }

	internal OnTilePostProcessPass(PostProcessData postProcessData) { }

	public void Dispose() { }

	private static void ExecuteFBFetchPass(PassData data, RasterGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal void Setup(ref Material onTileUberMaterial) { }

	private void SetupDithering(Material onTileUberMaterial, UniversalCameraData cameraData, PostProcessData data) { }

	private void SetupGrain(Material onTileUberMaterial, UniversalCameraData cameraData, FilmGrain filmgrain, PostProcessData data) { }

	private void SetupLut(Material material, ColorLookup colorLookup, ColorAdjustments colorAdjustments, int lutSize) { }

	private void SetupTonemapping(Material onTileUberMaterial, Tonemapping tonemapping, bool isHdrGrading) { }

	private void SetupVignette(Material material, XRPass xrPass, int width, int height, Vignette vignette) { }

	private TextureHandle TryGetCachedUserLutTextureHandle(ColorLookup colorLookup, RenderGraph renderGraph) { }

}

