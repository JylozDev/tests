namespace UnityEngine.Rendering.Universal;

internal class DrawRenderer2DPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<SetGlobalPassData, RasterGraphContext> <>9__12_0; //Field offset: 0x8
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__12_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__12_0(SetGlobalPassData data, RasterGraphContext context) { }

		internal void <Render>b__12_1(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal Light2DBlendStyle[] lightBlendStyles; //Field offset: 0x10
		internal Int32[] blendStyleIndices; //Field offset: 0x18
		internal float hdrEmulationScale; //Field offset: 0x20
		internal bool isSceneLit; //Field offset: 0x24
		internal bool layerUseLights; //Field offset: 0x25
		internal TextureHandle[] lightTextures; //Field offset: 0x28
		internal RendererListHandle rendererList; //Field offset: 0x30
		internal DebugRendererLists debugRendererLists; //Field offset: 0x40
		internal bool activeDebugHandler; //Field offset: 0x48

		public PassData() { }

	}

	private class SetGlobalPassData
	{
		internal TextureHandle[] lightTextures; //Field offset: 0x10

		public SetGlobalPassData() { }

	}

	private static readonly string k_RenderPass; //Field offset: 0x0
	private static readonly string k_SetLightBlendTexture; //Field offset: 0x8
	private static readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x10
	private static readonly ProfilingSampler m_SetLightBlendTextureProfilingSampler; //Field offset: 0x18
	private static readonly ShaderTagId k_CombinedRenderingPassName; //Field offset: 0x20
	private static readonly ShaderTagId k_LegacyPassName; //Field offset: 0x24
	private static readonly List<ShaderTagId> k_ShaderTags; //Field offset: 0x28
	private static readonly int k_HDREmulationScaleID; //Field offset: 0x30
	private static readonly int k_RendererColorID; //Field offset: 0x34

	private static DrawRenderer2DPass() { }

	public DrawRenderer2DPass() { }

	private static void Execute(RasterGraphContext context, PassData passData) { }

	public void Render(RenderGraph graph, ContextContainer frameData, Renderer2DData rendererData, ref LayerBatch[] layerBatches, int batchIndex, ref FilteringSettings filterSettings) { }

	private void SetGlobalLightTextures(RenderGraph graph, IRasterRenderGraphBuilder builder, TextureHandle[] lightTextures, ref LayerBatch layerBatch, Renderer2DData rendererData, bool isLightingActive) { }

}

