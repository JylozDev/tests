namespace Game.Rendering.WaterRendererFeature;

public class WaterShadingPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__4_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		public RendererListHandle RendererListHandle; //Field offset: 0x10

		public PassData() { }

	}

	private const string _waterShadingPassName = "WaterShading"; //Field offset: 0x0
	private readonly ShaderTagId _shaderTagId; //Field offset: 0x60

	public WaterShadingPass() { }

	private static void ExecutePass(PassData data, RasterGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

