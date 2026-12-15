namespace UnityEngine.Rendering.Universal;

internal class DrawShadow2DPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__6_0(PassData data, UnsafeGraphContext context) { }

	}

	public class PassData
	{
		internal LayerBatch layerBatch; //Field offset: 0x10
		internal Renderer2DData rendererData; //Field offset: 0x60
		internal TextureHandle[] shadowTextures; //Field offset: 0x68
		internal TextureHandle shadowDepth; //Field offset: 0x70
		internal bool isVolumetric; //Field offset: 0x80

		public PassData() { }

	}

	private static readonly string k_ShadowPass; //Field offset: 0x0
	private static readonly string k_ShadowVolumetricPass; //Field offset: 0x8
	private static readonly ProfilingSampler m_ProfilingSampler; //Field offset: 0x10
	private static readonly ProfilingSampler m_ProfilingSamplerVolume; //Field offset: 0x18

	private static DrawShadow2DPass() { }

	public DrawShadow2DPass() { }

	private static void ExecuteShadowPass(UnsafeCommandBuffer cmd, PassData passData, Light2D light, int batchIndex) { }

	public void Render(RenderGraph graph, ContextContainer frameData, Renderer2DData rendererData, ref LayerBatch layerBatch, int batchIndex, bool isVolumetric = false) { }

}

