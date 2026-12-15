namespace UnityEngine.Rendering.Universal;

internal sealed class StencilCrossFadeRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__8_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		public TextureHandle depthTarget; //Field offset: 0x10
		public Material[] stencilDitherMaskSeedMaterials; //Field offset: 0x20

		public PassData() { }

	}

	private Material[] m_StencilDitherMaskSeedMaterials; //Field offset: 0x10
	private readonly int _StencilDitherPattern; //Field offset: 0x18
	private readonly int _StencilRefDitherMask; //Field offset: 0x1C
	private readonly int _StencilWriteDitherMask; //Field offset: 0x20
	private readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x28

	internal StencilCrossFadeRenderPass(Shader shader) { }

	public void Dispose() { }

	private static void ExecutePass(RasterCommandBuffer cmd, RTHandle depthTarget, Material[] stencilDitherMaskSeedMaterials) { }

	public void Render(RenderGraph renderGraph, ScriptableRenderContext context, TextureHandle depthTarget) { }

}

