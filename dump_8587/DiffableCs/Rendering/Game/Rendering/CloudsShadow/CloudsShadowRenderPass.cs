namespace Game.Rendering.CloudsShadow;

public class CloudsShadowRenderPass : ScriptableRenderPass, IDisposable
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
		public RendererListHandle CloudsList; //Field offset: 0x10
		public Matrix4x4 WorldToCameraMatrix; //Field offset: 0x1C
		public Matrix4x4 ProjectionMatrix; //Field offset: 0x5C

		public PassData() { }

	}

	private const string _cloudsShadowCameraName = "CloudsShadowCamera"; //Field offset: 0x0
	private static readonly int _gridSizePropertyID; //Field offset: 0x0
	private static readonly int _spreadPropertyID; //Field offset: 0x4
	private static readonly int _cloudsShadowMapPropertyID; //Field offset: 0x8
	private readonly Settings _settings; //Field offset: 0x60
	private readonly Material _material; //Field offset: 0x68
	private Camera _cloudsShadowCamera; //Field offset: 0x70

	private static CloudsShadowRenderPass() { }

	public CloudsShadowRenderPass(Material material, Settings settings) { }

	private Camera CreateCloudsShadowCamera() { }

	public override void Dispose() { }

	private void EnsureCamera(Settings settings) { }

	private static void Execute(PassData data, RasterGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	private void SetupCameraSettings(Settings settings) { }

}

