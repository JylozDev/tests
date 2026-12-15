namespace Game.Rendering.OutZones;

public class OutZonesRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__9_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		public Material Material; //Field offset: 0x10

		public PassData() { }

	}

	private static readonly int _outZonesParams0Id; //Field offset: 0x0
	private static readonly int _outZonesParams1Id; //Field offset: 0x4
	private Material _material; //Field offset: 0x60
	private float2 _zoneCenterXZ; //Field offset: 0x68
	private float2 _zoneSizeXZ; //Field offset: 0x70
	private float2 _observerPositionXZ; //Field offset: 0x78

	private static OutZonesRenderPass() { }

	public OutZonesRenderPass() { }

	private static void ExecutePass(PassData data, RasterGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void SetupAdditionalData(Material material, float2 zoneCenterXZ, float2 zoneSizeXZ, float2 observerPositionXZ) { }

}

