namespace UnityEngine.Rendering.Universal;

internal class UpscalePass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__11_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10

		public PassData() { }

	}

	private static readonly string k_UpscalePass; //Field offset: 0x0
	private static readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x8
	private static readonly ProfilingSampler m_ExecuteProfilingSampler; //Field offset: 0x10
	private static Material m_BlitMaterial; //Field offset: 0x18
	private RTHandle source; //Field offset: 0x60
	private RTHandle destination; //Field offset: 0x68

	private static UpscalePass() { }

	public UpscalePass(RenderPassEvent evt, Material blitMaterial) { }

	public void Dispose() { }

	private static void ExecutePass(RasterCommandBuffer cmd, RTHandle source) { }

	public void Render(RenderGraph graph, Camera camera, in TextureHandle cameraColorAttachment, in TextureHandle upscaleHandle) { }

	public void Setup(RTHandle colorTargetHandle, int width, int height, FilterMode mode, RenderTextureDescriptor cameraTargetDescriptor, out RTHandle upscaleHandle) { }

}

