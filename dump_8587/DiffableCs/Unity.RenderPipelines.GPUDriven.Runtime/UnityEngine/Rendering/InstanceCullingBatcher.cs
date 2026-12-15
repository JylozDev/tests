namespace UnityEngine.Rendering;

internal class InstanceCullingBatcher : IDisposable
{
	private RenderersBatchersContext m_BatchersContext; //Field offset: 0x10
	private CPUDrawInstanceData m_DrawInstanceData; //Field offset: 0x18
	private BatchRendererGroup m_BRG; //Field offset: 0x20
	private NativeParallelHashMap<UInt32, BatchID> m_GlobalBatchIDs; //Field offset: 0x28
	private InstanceCuller m_Culler; //Field offset: 0x38
	private NativeParallelHashMap<EntityId, BatchMaterialID> m_BatchMaterialHash; //Field offset: 0x1D8
	private NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> m_PackedMaterialHash; //Field offset: 0x1E8
	private NativeParallelHashMap<EntityId, BatchMeshID> m_BatchMeshHash; //Field offset: 0x1F8
	private int m_CachedInstanceDataBufferLayoutVersion; //Field offset: 0x208
	private OnCullingCompleteCallback m_OnCompleteCallback; //Field offset: 0x210

	public NativeParallelHashMap<EntityId, BatchMaterialID> batchMaterialHash
	{
		 get { } //Length: 14
	}

	internal InstanceCuller culler
	{
		internal get { } //Length: 5
	}

	public NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> packedMaterialHash
	{
		 get { } //Length: 14
	}

	public InstanceCullingBatcher(RenderersBatchersContext batcherContext, InstanceCullingBatcherDesc desc, OnFinishedCulling onFinishedCulling) { }

	public void BuildBatch(NativeArray<InstanceHandle> instances, in GPUDrivenRendererGroupData rendererData, bool registerMaterialsAndMeshes) { }

	public void DestroyDrawInstances(NativeArray<InstanceHandle> instances) { }

	public void DestroyMaterials(NativeArray<EntityId> destroyedMaterials) { }

	public void DestroyMeshes(NativeArray<EntityId> destroyedMeshes) { }

	public override void Dispose() { }

	public NativeParallelHashMap<EntityId, BatchMaterialID> get_batchMaterialHash() { }

	internal InstanceCuller get_culler() { }

	public NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> get_packedMaterialHash() { }

	private BatchID GetBatchID(InstanceComponentGroup componentsOverriden) { }

	public ParallelBitArray GetCompactedVisibilityMasks(bool syncCullingJobs) { }

	public CPUDrawInstanceData GetDrawInstanceData() { }

	public void InstanceOccludersUpdated(int viewInstanceID, int subviewMask) { }

	public void OnBeginCameraRendering(Camera camera) { }

	public void OnEndCameraRendering(Camera camera) { }

	public void OnEndContextRendering() { }

	public void OnFinishedCulling(IntPtr customCullingResult) { }

	public JobHandle OnPerformCulling(BatchRendererGroup rendererGroup, BatchCullingContext cc, BatchCullingOutput cullingOutput, IntPtr userContext) { }

	public void PostCullBeginCameraRendering(RenderRequestBatcherContext context) { }

	private void RegisterBatchMaterials(in NativeArray<EntityId>& usedMaterialIDs, in NativeArray<GPUDrivenPackedMaterialData>& usedPackedMaterialDatas) { }

	private void RegisterBatchMeshes(NativeArray<EntityId> meshIDs) { }

	public JobHandle SchedulePackedMaterialCacheUpdate(NativeArray<EntityId> materialIDs, NativeArray<GPUDrivenPackedMaterialData> packedMaterialDatas) { }

	public void UpdateFrame() { }

	private void UpdateInstanceDataBufferLayoutVersion() { }

}

