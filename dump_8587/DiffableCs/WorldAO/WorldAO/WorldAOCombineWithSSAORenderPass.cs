namespace WorldAO;

public class WorldAOCombineWithSSAORenderPass : ScriptableRenderPass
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
		public Vector4 WorldAOParams; //Field offset: 0x10
		public Vector4 WorldAOParams2; //Field offset: 0x20
		public TextureHandle TopDownDepthRT; //Field offset: 0x30
		public Material Material; //Field offset: 0x40

		public PassData() { }

	}

	private readonly Material _material; //Field offset: 0x60
	private WorldAORenderGeometryRenderPass _worldAORenderGeometryRenderPass; //Field offset: 0x68
	private WorldAOVolumeComponent _volumeComponent; //Field offset: 0x70

	public WorldAOCombineWithSSAORenderPass(Material material) { }

	private static void ExecutePass(PassData passData, RasterGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void SetupAdditionalData(WorldAOVolumeComponent volumeComponent, WorldAORenderGeometryRenderPass worldAORenderGeometryRenderPass) { }

}

