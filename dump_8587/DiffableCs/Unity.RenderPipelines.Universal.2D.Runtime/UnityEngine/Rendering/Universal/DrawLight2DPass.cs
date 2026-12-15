namespace UnityEngine.Rendering.Universal;

internal class DrawLight2DPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__16_0; //Field offset: 0x8
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__16_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__16_0(PassData data, RasterGraphContext context) { }

		internal void <Render>b__16_1(PassData data, RasterGraphContext context) { }

	}

	public class PassData
	{
		internal LayerBatch layerBatch; //Field offset: 0x10
		internal Renderer2DData rendererData; //Field offset: 0x60
		internal bool isVolumetric; //Field offset: 0x68
		internal TextureHandle normalMap; //Field offset: 0x6C
		internal TextureHandle[] shadowTextures; //Field offset: 0x80
		internal int lightTextureIndex; //Field offset: 0x88

		public PassData() { }

	}

	private static readonly string k_LightPass; //Field offset: 0x0
	private static readonly string k_LightSRTPass; //Field offset: 0x8
	private static readonly string k_LightVolumetricPass; //Field offset: 0x10
	private static readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x18
	private static readonly ProfilingSampler m_ProfilingSampleSRT; //Field offset: 0x20
	private static readonly ProfilingSampler m_ProfilingSamplerVolume; //Field offset: 0x28
	internal static readonly int k_InverseHDREmulationScaleID; //Field offset: 0x30
	internal static readonly string k_NormalMapID; //Field offset: 0x38
	internal static readonly string k_ShadowMapID; //Field offset: 0x40
	internal static MaterialPropertyBlock s_PropertyBlock; //Field offset: 0x48
	private TextureHandle[] intermediateTexture; //Field offset: 0x60

	private static DrawLight2DPass() { }

	public DrawLight2DPass() { }

	private static void Execute(RasterCommandBuffer cmd, PassData passData, ref LayerBatch layerBatch, int lightTextureIndex) { }

	private void InitializeRenderPass(IRasterRenderGraphBuilder builder, ContextContainer frameData, PassData passData, Renderer2DData rendererData, ref LayerBatch layerBatch, int batchIndex, bool isVolumetric = false) { }

	internal void Render(RenderGraph graph, ContextContainer frameData, Renderer2DData rendererData, ref LayerBatch layerBatch, int batchIndex, bool isVolumetric = false) { }

	internal void Setup(RenderGraph renderGraph, ref Renderer2DData rendererData) { }

	private static bool TryGetShadowIndex(ref LayerBatch layerBatch, int lightIndex, out int shadowIndex) { }

}

