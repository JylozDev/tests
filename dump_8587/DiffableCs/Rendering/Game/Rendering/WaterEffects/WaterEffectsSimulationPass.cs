namespace Game.Rendering.WaterEffects;

public class WaterEffectsSimulationPass : ScriptableRenderPass, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<ResetPassData, ComputeGraphContext> <>9__25_0; //Field offset: 0x8
		public static BaseRenderFunc<SimulationPassData, ComputeGraphContext> <>9__25_1; //Field offset: 0x10
		public static BaseRenderFunc<NormalPassData, ComputeGraphContext> <>9__25_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__25_0(ResetPassData passData, ComputeGraphContext context) { }

		internal void <RecordRenderGraph>b__25_1(SimulationPassData simulationPassData, ComputeGraphContext context) { }

		internal void <RecordRenderGraph>b__25_2(NormalPassData passData, ComputeGraphContext context) { }

	}

	private class NormalPassData
	{
		public ComputeShader FeedbackShader; //Field offset: 0x10
		public int Kernel; //Field offset: 0x18
		public TextureHandle Height; //Field offset: 0x1C
		public TextureHandle Normal; //Field offset: 0x2C
		public float2 SimulationScaleWS; //Field offset: 0x3C
		public int2 SimulationResolution; //Field offset: 0x44
		public float2 SimulationOffsetWS; //Field offset: 0x4C
		public bool IsOcean; //Field offset: 0x54
		public bool UpdateNormals; //Field offset: 0x55

		public NormalPassData() { }

	}

	private class ResetPassData
	{
		public ComputeShader FeedbackShader; //Field offset: 0x10
		public int Kernel; //Field offset: 0x18
		public TextureHandle PreviousState; //Field offset: 0x1C
		public TextureHandle CurrentState; //Field offset: 0x2C
		public int2 SimulationResolution; //Field offset: 0x3C

		public ResetPassData() { }

	}

	private class SimulationPassData
	{
		public bool EmitOneShotEmitters; //Field offset: 0x10
		public ComputeShader FeedbackShader; //Field offset: 0x18
		public int SimulationKernel; //Field offset: 0x20
		public TextureHandle PreviousState; //Field offset: 0x24
		public TextureHandle CurrentState; //Field offset: 0x34
		public TextureHandle ResultState; //Field offset: 0x44
		public BufferHandle EmitterSDFs; //Field offset: 0x54
		public BufferHandle EmitterCellCounts; //Field offset: 0x60
		public BufferHandle EmitterCellSdfIndices; //Field offset: 0x6C
		public float Dispersion; //Field offset: 0x78
		public float2 SimulationOffsetWS; //Field offset: 0x7C
		public float2 SimulationScaleWS; //Field offset: 0x84
		public float2 PreviousStateOffsetWS; //Field offset: 0x8C
		public float2 CurrentStateOffsetWS; //Field offset: 0x94
		public float2 EmitterGridOriginWS; //Field offset: 0x9C
		public float WaterSurfacePositionWSY; //Field offset: 0xA4
		public int EmitterSdfCount; //Field offset: 0xA8
		public int EmitterCellSdfStride; //Field offset: 0xAC
		public int2 SimulationResolution; //Field offset: 0xB0

		public SimulationPassData() { }

	}

	private const float _simulationTimeStep = 0,01666667; //Field offset: 0x0
	private const int _maxSimulationStepsPerFrame = 3; //Field offset: 0x0
	private readonly WaterEffectsSettings _settings; //Field offset: 0x60
	private readonly int _clearSimulationKernel; //Field offset: 0x68
	private readonly int _runSimulationKernel; //Field offset: 0x6C
	private readonly int _calculateNormalsKernel; //Field offset: 0x70
	private readonly RTHandle[] _statesRTHandles; //Field offset: 0x78
	private readonly float2[] _stateOffsetsWS; //Field offset: 0x80
	private RTHandle _normalRTHandle; //Field offset: 0x88
	private int _currentTextureIndex; //Field offset: 0x90
	private int2 _simulationTextureResolution; //Field offset: 0x94
	private float2 _simulationScaleWS; //Field offset: 0x9C
	private WaterEffectsReceiver _receiver; //Field offset: 0xA8
	private WaterEffectsReceiver _recordedReceiver; //Field offset: 0xB0
	private bool _recordedIsOcean; //Field offset: 0xB8
	private float _recordedWaterSurfacePositionWSY; //Field offset: 0xBC
	private float2 _cameraPositionWS; //Field offset: 0xC0
	private bool _isInitialized; //Field offset: 0xC8
	private double _simulationAccumulator; //Field offset: 0xD0
	private int _lastSimulationFrame; //Field offset: 0xD8

	public WaterEffectsSimulationPass(WaterEffectsSettings settings) { }

	public override void Dispose() { }

	private void EnsureTexturesSize(float2 simulationScaleWS, out bool resolutionChanged) { }

	private static void ExecuteNormalPass(NormalPassData data, ComputeGraphContext context) { }

	private static void ExecuteResetPass(ResetPassData data, ComputeGraphContext context) { }

	private static void ExecuteSimulationPass(SimulationPassData data, ComputeGraphContext context) { }

	private int2 GetSimulationResolution(float2 simulationScaleWS) { }

	private float2 GetSimulationScaleWS() { }

	private int GetSimulationStepCount(bool resetSimulation) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void SetReceiver(WaterEffectsReceiver receiver, Vector3 cameraPositionWS) { }

}

