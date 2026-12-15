namespace UnityEngine.Rendering.Universal;

internal class CopyCameraSortingLayerPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__10_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10

		public PassData() { }

	}

	private static readonly string k_CopyCameraSortingLayerPass; //Field offset: 0x0
	private static readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x8
	private static readonly ProfilingSampler m_ExecuteProfilingSampler; //Field offset: 0x10
	internal static readonly string k_CameraSortingLayerTexture; //Field offset: 0x18
	internal static readonly int k_CameraSortingLayerTextureId; //Field offset: 0x20
	private static Material m_BlitMaterial; //Field offset: 0x28

	private static CopyCameraSortingLayerPass() { }

	public CopyCameraSortingLayerPass(Material blitMaterial) { }

	public static void ConfigureDescriptor(Downsampling downsamplingMethod, ref RenderTextureDescriptor descriptor, out FilterMode filterMode) { }

	private static void Execute(RasterCommandBuffer cmd, RTHandle source) { }

	public void Render(RenderGraph graph, ContextContainer frameData) { }

}

