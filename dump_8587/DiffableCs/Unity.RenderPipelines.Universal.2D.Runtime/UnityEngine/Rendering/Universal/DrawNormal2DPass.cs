namespace UnityEngine.Rendering.Universal;

internal class DrawNormal2DPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__5_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal RendererListHandle rendererList; //Field offset: 0x10

		public PassData() { }

	}

	private static readonly string k_NormalPass; //Field offset: 0x0
	private static readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x8
	private static readonly ShaderTagId k_NormalsRenderingPassName; //Field offset: 0x10

	private static DrawNormal2DPass() { }

	public DrawNormal2DPass() { }

	private static void Execute(RasterCommandBuffer cmd, PassData passData) { }

	public void Render(RenderGraph graph, ContextContainer frameData, Renderer2DData rendererData, ref LayerBatch layerBatch, int batchIndex) { }

}

