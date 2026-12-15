namespace Game.Rendering.TransparentMotionVectors;

public class TransparentDepthPostpassPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__6_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		public RendererListHandle ObjectsToRender; //Field offset: 0x10

		public PassData() { }

	}

	private readonly List<ShaderTagId> _shaderTagIdList; //Field offset: 0x60
	private FilteringSettings _filteringSettings; //Field offset: 0x68
	private RTHandle _cameraDepthTexture; //Field offset: 0x88
	private bool _rtInitialized; //Field offset: 0x90

	public TransparentDepthPostpassPass() { }

	private static void ExecutePass(PassData data, RasterGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

