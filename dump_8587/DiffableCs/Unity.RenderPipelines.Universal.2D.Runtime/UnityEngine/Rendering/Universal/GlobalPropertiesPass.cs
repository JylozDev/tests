namespace UnityEngine.Rendering.Universal;

internal class GlobalPropertiesPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Setup>b__3_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal Vector2Int screenParams; //Field offset: 0x10

		public PassData() { }

	}

	private static readonly string k_SetGlobalProperties; //Field offset: 0x0
	private static readonly ProfilingSampler m_SetGlobalPropertiesProfilingSampler; //Field offset: 0x8

	private static GlobalPropertiesPass() { }

	public GlobalPropertiesPass() { }

	internal static void Setup(RenderGraph graph, ContextContainer frameData, Renderer2DData rendererData, UniversalCameraData cameraData, bool useLights) { }

}

