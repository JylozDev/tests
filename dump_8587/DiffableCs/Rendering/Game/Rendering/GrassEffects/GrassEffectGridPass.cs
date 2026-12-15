namespace Game.Rendering.GrassEffects;

public class GrassEffectGridPass : ScriptableRenderPass, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, ComputeGraphContext> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__16_0(PassData data, ComputeGraphContext context) { }

	}

	private class PassData
	{
		public ComputeShader ComputeShader; //Field offset: 0x10
		public int UpdateGridKernel; //Field offset: 0x18
		public int RasterizeSDFsKernel; //Field offset: 0x1C
		public TextureHandle PreviousGrid; //Field offset: 0x20
		public TextureHandle ResultGrid; //Field offset: 0x30
		public BufferHandle EmitterSDFs; //Field offset: 0x40
		public float3 GridOriginWS; //Field offset: 0x4C
		public float3 PreviousGridOriginWS; //Field offset: 0x58
		public float DeltaTime; //Field offset: 0x64
		public int SDFsCount; //Field offset: 0x68
		public bool HistoryValid; //Field offset: 0x6C
		public float EmitterBendStrength; //Field offset: 0x70

		public PassData() { }

	}

	public const int HorizontalGridResolution = 128; //Field offset: 0x0
	private const int _verticalGridResolution = 32; //Field offset: 0x0
	private const float _gridCellSize = 0,5; //Field offset: 0x0
	private const int _sdfThreadCount = 64; //Field offset: 0x0
	private static readonly int _updateGridHorizontalGroupCount; //Field offset: 0x0
	private static readonly int _updateGridVerticalGroupCount; //Field offset: 0x4
	private readonly Settings _settings; //Field offset: 0x60
	private readonly ComputeShader _computeShader; //Field offset: 0x68
	private readonly int _updateGridKernel; //Field offset: 0x70
	private readonly int _rasterizeSDFsKernel; //Field offset: 0x74
	private readonly RTHandle[] _gridTextures; //Field offset: 0x78
	private int _currentTextureIndex; //Field offset: 0x80
	private float3 _previousGridOriginWS; //Field offset: 0x84
	private bool _isInitialized; //Field offset: 0x90

	private static GrassEffectGridPass() { }

	public GrassEffectGridPass(Settings settings) { }

	public override void Dispose() { }

	private static void ExecutePass(PassData data, ComputeGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

