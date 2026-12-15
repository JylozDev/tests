namespace UnityEngine.Rendering;

internal struct InstanceCuller : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<InstanceOcclusionTestPassData, ComputeGraphContext> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <InstanceOcclusionTest>b__28_0(InstanceOcclusionTestPassData data, ComputeGraphContext context) { }

	}

	private struct AnimatedFadeData
	{
		public int cameraID; //Field offset: 0x0
		public JobHandle jobHandle; //Field offset: 0x8

	}

	private class InstanceOcclusionTestPassData
	{
		public OcclusionCullingSettings settings; //Field offset: 0x10
		public InstanceOcclusionTestSubviewSettings subviewSettings; //Field offset: 0x1C
		public OccluderHandles occluderHandles; //Field offset: 0x30
		public IndirectBufferContextHandles bufferHandles; //Field offset: 0x4C

		public InstanceOcclusionTestPassData() { }

	}

	private static class ShaderIDs
	{
		public static readonly int InstanceOcclusionCullerShaderVariables; //Field offset: 0x0
		public static readonly int _DrawInfo; //Field offset: 0x4
		public static readonly int _InstanceInfo; //Field offset: 0x8
		public static readonly int _DispatchArgs; //Field offset: 0xC
		public static readonly int _DrawArgs; //Field offset: 0x10
		public static readonly int _InstanceIndices; //Field offset: 0x14
		public static readonly int _InstanceDataBuffer; //Field offset: 0x18
		public static readonly int _OccluderDepthPyramid; //Field offset: 0x1C
		public static readonly int _OcclusionDebugCounters; //Field offset: 0x20

		private static ShaderIDs() { }

	}

	private NativeParallelHashMap<Int32, AnimatedFadeData> m_LODParamsToCameraID; //Field offset: 0x0
	private ParallelBitArray m_CompactedVisibilityMasks; //Field offset: 0x10
	private JobHandle m_CompactedVisibilityMasksJobsHandle; //Field offset: 0x30
	private IndirectBufferContextStorage m_IndirectStorage; //Field offset: 0x40
	private OcclusionTestComputeShader m_OcclusionTestShader; //Field offset: 0xC8
	private int m_ResetDrawArgsKernel; //Field offset: 0xE8
	private int m_CopyInstancesKernel; //Field offset: 0xEC
	private int m_CullInstancesKernel; //Field offset: 0xF0
	private DebugRendererBatcherStats m_DebugStats; //Field offset: 0xF8
	private InstanceCullerSplitDebugArray m_SplitDebugArray; //Field offset: 0x100
	private InstanceOcclusionEventDebugArray m_OcclusionEventDebugArray; //Field offset: 0x120
	private ProfilingSampler m_ProfilingSampleInstanceOcclusionTest; //Field offset: 0x178
	private NativeArray<InstanceOcclusionCullerShaderVariables> m_ShaderVariables; //Field offset: 0x180
	private ComputeBuffer m_ConstantBuffer; //Field offset: 0x190
	private CommandBuffer m_CommandBuffer; //Field offset: 0x198

	private void AddOcclusionCullingDispatch(ComputeCommandBuffer cmd, in OcclusionCullingSettings settings, in InstanceOcclusionTestSubviewSettings subviewSettings, in IndirectBufferContextHandles bufferHandles, in OccluderHandles occluderHandles, RenderersBatchersContext batchersContext) { }

	private JobHandle AnimateCrossFades(CPUPerCameraInstanceData perCameraInstanceData, BatchCullingContext cc, out PerCameraInstanceDataArrays cameraInstanceData, out bool hasAnimatedCrossfade) { }

	private int ComputeWorstCaseDrawCommandCount(in BatchCullingContext cc, BinningConfig binningConfig, CPUDrawInstanceData drawInstanceData) { }

	private JobHandle CreateCompactedVisibilityMaskJob(in ReadOnly instanceData, NativeArray<Byte> rendererVisibilityMasks, JobHandle cullingJobHandle) { }

	public JobHandle CreateCullJobTree(in BatchCullingContext cc, BatchCullingOutput cullingOutput, in ReadOnly instanceData, in ReadOnly sharedInstanceData, in CPUPerCameraInstanceData perCameraInstanceData, in ReadOnly instanceDataBuffer, NativeList<LODGroupCullingData> lodGroupCullingData, CPUDrawInstanceData drawInstanceData, NativeParallelHashMap<UInt32, BatchID> batchIDs, float smallMeshScreenPercentage, OcclusionCullingCommon occlusionCullingCommon) { }

	private JobHandle CreateFrustumCullingJob(in BatchCullingContext cc, in ReadOnly instanceData, in ReadOnly sharedInstanceData, in CPUPerCameraInstanceData perCameraInstanceData, NativeList<LODGroupCullingData> lodGroupCullingData, in BinningConfig binningConfig, float smallMeshScreenPercentage, OcclusionCullingCommon occlusionCullingCommon, NativeArray<Byte> rendererVisibilityMasks, NativeArray<Byte> rendererMeshLodSettings, NativeArray<Byte> rendererCrossFadeValues) { }

	public override void Dispose() { }

	private void DisposeCompactVisibilityMasks() { }

	private void DisposeSceneViewHiddenBits() { }

	internal void EnsureValidOcclusionTestResults(int viewInstanceID) { }

	private void FlushDebugCounters() { }

	public ParallelBitArray GetCompactedVisibilityMasks(bool syncCullingJobs) { }

	internal void Init(GPUResidentDrawerResources resources, DebugRendererBatcherStats debugStats = null) { }

	public void InstanceOccludersUpdated(int viewInstanceID, int subviewMask, RenderersBatchersContext batchersContext) { }

	public void InstanceOcclusionTest(RenderGraph renderGraph, in OcclusionCullingSettings settings, ReadOnlySpan<SubviewOcclusionTest> subviewOcclusionTests, RenderersBatchersContext batchersContext) { }

	public void OnBeginCameraRendering(Camera camera) { }

	private void OnBeginSceneViewCameraRendering() { }

	public void OnEndCameraRendering(Camera camera) { }

	private void OnEndSceneViewCameraRendering() { }

	public void UpdateFrame(int cameraCount) { }

}

