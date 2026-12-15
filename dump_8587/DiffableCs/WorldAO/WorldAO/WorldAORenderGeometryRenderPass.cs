namespace WorldAO;

public class WorldAORenderGeometryRenderPass : ScriptableRenderPass, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__21_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__21_0(PassData data, UnsafeGraphContext context) { }

	}

	private class PassData
	{
		public Material Material; //Field offset: 0x10
		public Camera Camera; //Field offset: 0x18
		public RendererListHandle ObjectsToRender; //Field offset: 0x20
		public TextureHandle TopDownDepthRT; //Field offset: 0x2C
		public TextureHandle TopDownDepthRT2; //Field offset: 0x3C
		public TextureHandle TopDownDepthRT3; //Field offset: 0x4C
		public TextureHandle BlurRT; //Field offset: 0x5C
		public TextureHandle BlurRT2; //Field offset: 0x6C
		public int TempTexturesWidth; //Field offset: 0x7C
		public int TempTexturesHeight; //Field offset: 0x80
		public bool NeedToLimitOccluderHeight; //Field offset: 0x84
		public float LimitOccluderHeight; //Field offset: 0x88
		public bool NeedToDilate; //Field offset: 0x8C
		public int DilationPassesCount; //Field offset: 0x90
		public bool NeedToBlur; //Field offset: 0x94
		public int BlurPassesCount; //Field offset: 0x98
		public bool DownSampling; //Field offset: 0x9C

		public PassData() { }

	}

	private static readonly ShaderTagId _shaderTagId; //Field offset: 0x0
	private const string _topDownDepthRTName = "_WorldAOTopDownDepth"; //Field offset: 0x0
	private const string _topDownDepthRTName2 = "_WorldAOTopDownDepth2"; //Field offset: 0x0
	private const string _topDownDepthRTName3 = "_WorldAOTopDownDepth3"; //Field offset: 0x0
	private const string _blurRTName = "_WorldAOBlurRT"; //Field offset: 0x0
	private const string _blurRTName2 = "_WorldAOBlurRT2"; //Field offset: 0x0
	private readonly Settings _settings; //Field offset: 0x60
	private readonly Material _material; //Field offset: 0x68
	private RTHandle _topDownDepthRT; //Field offset: 0x70
	private RTHandle _topDownDepthRT2; //Field offset: 0x78
	private RTHandle _topDownDepthRT3; //Field offset: 0x80
	private RTHandle _blurRT; //Field offset: 0x88
	private RTHandle _blurRT2; //Field offset: 0x90
	private RTHandle _resultRT; //Field offset: 0x98
	private WorldAOVolumeComponent _volumeComponent; //Field offset: 0xA0
	private Camera _camera; //Field offset: 0xA8

	public RTHandle GetTopDownDepthRT
	{
		 get { } //Length: 8
	}

	private static WorldAORenderGeometryRenderPass() { }

	public WorldAORenderGeometryRenderPass(Settings settings, Material material) { }

	public override void Dispose() { }

	private void EnsureCamera() { }

	private static void ExecutePass(PassData passData, UnsafeGraphContext context) { }

	public RTHandle get_GetTopDownDepthRT() { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void ReleaseAllTexturesExceptResult() { }

	public void SetupAdditionalData(WorldAOVolumeComponent volumeComponent) { }

	private void SetupCameraSettings() { }

}

