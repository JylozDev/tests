namespace Game.Rendering.SDFEffects;

public class SDFEffectsGridPass : ScriptableRenderPass, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, ComputeGraphContext> <>9__30_0; //Field offset: 0x8
		public static BaseRenderFunc<GlobalPassData, ComputeGraphContext> <>9__30_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__30_0(PassData data, ComputeGraphContext context) { }

		internal void <RecordRenderGraph>b__30_1(GlobalPassData data, ComputeGraphContext context) { }

	}

	private class GlobalPassData
	{
		public GraphicsBuffer EmitterSDFs; //Field offset: 0x10
		public GraphicsBuffer EmitterCellCounts; //Field offset: 0x18
		public GraphicsBuffer EmitterCellSdfIndices; //Field offset: 0x20
		public float2 GridOriginWS; //Field offset: 0x28
		public int SdfCount; //Field offset: 0x30
		public int CellSdfStride; //Field offset: 0x34

		public GlobalPassData() { }

	}

	private class PassData
	{
		public ComputeShader ComputeShader; //Field offset: 0x10
		public int ClearEmitterGridKernel; //Field offset: 0x18
		public int BuildEmitterGridKernel; //Field offset: 0x1C
		public BufferHandle EmitterSDFs; //Field offset: 0x20
		public BufferHandle EmitterCellCounts; //Field offset: 0x2C
		public BufferHandle EmitterCellSdfIndices; //Field offset: 0x38
		public float2 GridOriginWS; //Field offset: 0x44
		public int SdfCount; //Field offset: 0x4C
		public int CellSdfStride; //Field offset: 0x50

		public PassData() { }

	}

	private const int _gridResolution = 64; //Field offset: 0x0
	private const float _capsuleSdfType = 3; //Field offset: 0x0
	private const float _boxSdfType = 1; //Field offset: 0x0
	private const float _sphereSdfType = 0; //Field offset: 0x0
	private const int _buildGridThreadCount = 64; //Field offset: 0x0
	private const int _clearGridThreadCount = 64; //Field offset: 0x0
	private const float _cylinderSdfType = 2; //Field offset: 0x0
	private const int _gridCellCount = 4096; //Field offset: 0x0
	private static readonly float _emitterCullDistance; //Field offset: 0x0
	private const float _maxSdfRadius = 10; //Field offset: 0x0
	private const int _maxSdfsPerCell = 64; //Field offset: 0x0
	private const float _gridCellSize = 1; //Field offset: 0x0
	private static readonly float _emitterCullDistanceSq; //Field offset: 0x4
	private readonly ComputeShader _computeShader; //Field offset: 0x60
	private readonly int _clearEmitterGridKernel; //Field offset: 0x68
	private readonly int _buildEmitterGridKernel; //Field offset: 0x6C
	private readonly Dictionary<SDFEffectView, EmitterRuntimeData> _allEmitters; //Field offset: 0x70
	private readonly List<EmitterSdfData> _emitterSDFsIntersectingGrid; //Field offset: 0x78
	private readonly List<SDFEffectView> _oneFrameWaterEmittersIntersectingGrid; //Field offset: 0x80
	private GraphicsBuffer _emitterSDFsBuffer; //Field offset: 0x88
	private GraphicsBuffer _emitterCellCountsBuffer; //Field offset: 0x90
	private GraphicsBuffer _emitterCellSdfIndicesBuffer; //Field offset: 0x98
	private int _emitterSDFsCapacity; //Field offset: 0xA0
	private float2 _gridOriginWS; //Field offset: 0xA4

	private static SDFEffectsGridPass() { }

	public SDFEffectsGridPass(ComputeShader computeShader) { }

	private static void BindGlobals(GlobalPassData data, ComputeGraphContext context) { }

	private void CollectBoxSDFs(SDFEffectView emitter, EmitterRuntimeData runtimeData, float emissionIntensity, Vector4 effectParameters) { }

	private void CollectCapsuleSDFs(SDFEffectView emitter, EmitterRuntimeData runtimeData, float emissionIntensity, Vector4 effectParameters) { }

	private void CollectCylinderSDFs(SDFEffectView emitter, EmitterRuntimeData runtimeData, float emissionIntensity, Vector4 effectParameters) { }

	private void CollectEmitterSDFsThatIntersectGrid() { }

	private void CollectSphereSDFs(SDFEffectView emitter, EmitterRuntimeData runtimeData, float emissionIntensity, Vector4 effectParameters) { }

	public override void Dispose() { }

	public void DrawGizmos() { }

	private void EnsureEmitterBuffers(int sdfCount) { }

	private static void ExecutePass(PassData data, ComputeGraphContext context) { }

	private static float GetEmissionIntensity(SDFEffectView view, ref MotionData runtimeData, Vector3 currentPosition) { }

	private static float GetRelativeEmissionIntensity(SDFEffectView view, Transform relativeTransform, Vector3 localCenter, Vector3 currentPosition, ref MotionData runtimeData, float ownerEmissionIntensity) { }

	private bool IntersectsGrid(Vector3 center, float2 halfExtents) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void RegisterEmitter(SDFEffectView sdfEffectView) { }

	public void UnregisterEmitter(SDFEffectView sdfEffectView) { }

}

