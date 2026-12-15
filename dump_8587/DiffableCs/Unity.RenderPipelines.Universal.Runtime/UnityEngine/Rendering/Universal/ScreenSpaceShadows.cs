namespace UnityEngine.Rendering.Universal;

[DisallowMultipleRendererFeature("Screen Space Shadows")]
[SupportedOnRenderer(typeof(UniversalRendererData))]
[Tooltip("Screen Space Shadows")]
internal class ScreenSpaceShadows : ScriptableRendererFeature
{
	private class ScreenSpaceShadowsPass : ScriptableRenderPass
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__7_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal void <RecordRenderGraph>b__7_0(PassData data, UnsafeGraphContext rgContext) { }

		}

		private class PassData
		{
			internal TextureHandle target; //Field offset: 0x10
			internal Material material; //Field offset: 0x20

			public PassData() { }

		}

		private Material m_Material; //Field offset: 0x60
		private ScreenSpaceShadowsSettings m_CurrentSettings; //Field offset: 0x68
		private int m_ScreenSpaceShadowmapTextureID; //Field offset: 0x70

		internal ScreenSpaceShadowsPass() { }

		private static void ExecutePass(UnsafeCommandBuffer cmd, PassData data, RTHandle target) { }

		private void InitPassData(ref PassData passData) { }

		public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

		internal bool Setup(ScreenSpaceShadowsSettings featureSettings, Material material) { }

	}

	private class ScreenSpaceShadowsPostPass : ScriptableRenderPass
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static BaseRenderFunc<PassData, RasterGraphContext> <>9__3_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal void <RecordRenderGraph>b__3_0(PassData data, RasterGraphContext rgContext) { }

		}

		public class PassData
		{
			internal UniversalShadowData shadowData; //Field offset: 0x10

			public PassData() { }

		}


		internal ScreenSpaceShadowsPostPass() { }

		private static void ExecutePass(RasterCommandBuffer cmd, UniversalShadowData shadowData) { }

		public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	}

	private const string k_ShaderName = "Hidden/Universal Render Pipeline/ScreenSpaceShadows"; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	private Shader m_Shader; //Field offset: 0x20
	[SerializeField]
	private ScreenSpaceShadowsSettings m_Settings; //Field offset: 0x28
	private Material m_Material; //Field offset: 0x30
	private ScreenSpaceShadowsPass m_SSShadowsPass; //Field offset: 0x38
	private ScreenSpaceShadowsPostPass m_SSShadowsPostPass; //Field offset: 0x40

	public ScreenSpaceShadows() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	private bool LoadMaterial() { }

}

