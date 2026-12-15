namespace UnityEngine.Rendering;

public class GPUResidentDrawer
{
	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	private struct FindRenderersFromMaterialOrMeshJob : IJobParallelForBatch
	{
		public const int k_BatchSize = 128; //Field offset: 0x0
		[ReadOnly]
		public ReadOnly<EntityId> materialIDs; //Field offset: 0x0
		[ReadOnly]
		public ReadOnly<SmallEntityIdArray> materialIDArrays; //Field offset: 0x8
		[ReadOnly]
		public ReadOnly<EntityId> meshIDs; //Field offset: 0x18
		[ReadOnly]
		public ReadOnly<EntityId> meshIDArray; //Field offset: 0x28
		[ReadOnly]
		public ReadOnly<EntityId> rendererGroupIDs; //Field offset: 0x38
		[ReadOnly]
		public ReadOnly<EntityId> sortedExcludeRendererIDs; //Field offset: 0x48
		[WriteOnly]
		public ParallelWriter<EntityId> selectedRenderGroupsForMaterials; //Field offset: 0x58
		[WriteOnly]
		public ParallelWriter<EntityId> selectedRenderGroupsForMeshes; //Field offset: 0x60

		public override void Execute(int startIndex, int count) { }

	}

	private static class Strings
	{
		public static readonly string drawerModeDisabled; //Field offset: 0x0
		public static readonly string allowInEditModeDisabled; //Field offset: 0x8
		public static readonly string notGPUResidentRenderPipeline; //Field offset: 0x10
		public static readonly string rawBufferNotSupportedByPlatform; //Field offset: 0x18
		public static readonly string kernelNotPresent; //Field offset: 0x20
		public static readonly string batchRendererGroupShaderStrippingModeInvalid; //Field offset: 0x28
		public static readonly string visionOSNotSupported; //Field offset: 0x30

		private static Strings() { }

	}

	private static GPUResidentDrawer s_Instance; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <MaintainContext>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <ForceOcclusion>k__BackingField; //Field offset: 0x9
	private IntPtr m_ContextIntPtr; //Field offset: 0x10
	private GPUResidentDrawerSettings m_Settings; //Field offset: 0x18
	private GPUDrivenProcessor m_GPUDrivenProcessor; //Field offset: 0x30
	private RenderersBatchersContext m_BatchersContext; //Field offset: 0x38
	private GPUResidentBatcher m_Batcher; //Field offset: 0x40
	private ObjectDispatcher m_Dispatcher; //Field offset: 0x48

	internal GPUResidentBatcher batcher
	{
		internal get { } //Length: 5
	}

	internal static bool ForceOcclusion
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		internal set { } //Length: 60
	}

	internal static GPUResidentDrawer instance
	{
		internal get { } //Length: 54
	}

	internal static bool MaintainContext
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		internal set { } //Length: 60
	}

	internal GPUResidentDrawerSettings settings
	{
		internal get { } //Length: 21
	}

	private GPUResidentDrawer(GPUResidentDrawerSettings settings, int maxInstanceCount, int maxTreeInstanceCount) { }

	private InstanceHandle AppendNewInstance(int rendererGroupID, in Matrix4x4 instanceTransform) { }

	private void ClassifyMaterials(NativeArray<EntityId> materials, out NativeList<EntityId>& unsupportedMaterials, out NativeList<EntityId>& supportedMaterials, out NativeList<GPUDrivenPackedMaterialData>& supportedPackedMaterialDatas, Allocator allocator) { }

	private static void CleanUp() { }

	private void Dispose() { }

	private ValueTuple<NativeList`1<EntityId>, NativeList`1<EntityId>> FindRenderersFromMaterialsOrMeshes(NativeArray<EntityId> sortedExcludeRenderers, NativeHashSet<EntityId> materials, NativeArray<EntityId> meshes, Allocator rendererListAllocator) { }

	private NativeList<EntityId> FindUnsupportedRenderers(NativeArray<EntityId> unsupportedMaterials) { }

	private void FreeInstances(NativeArray<InstanceHandle> instances) { }

	private void FreeRendererGroupInstances(NativeArray<EntityId> rendererGroupIDs, NativeArray<EntityId> unsupportedRendererGroupIDs) { }

	internal GPUResidentBatcher get_batcher() { }

	[CompilerGenerated]
	internal static bool get_ForceOcclusion() { }

	internal static GPUResidentDrawer get_instance() { }

	[CompilerGenerated]
	internal static bool get_MaintainContext() { }

	internal GPUResidentDrawerSettings get_settings() { }

	internal static DebugRendererBatcherStats GetDebugStats() { }

	internal static GPUResidentDrawerSettings GetGlobalSettingsFromRPAsset() { }

	private NativeHashSet<EntityId> GetMaterialsWithChangedPackedMaterial(NativeArray<EntityId> materials, NativeArray<GPUDrivenPackedMaterialData> packedMaterialDatas, Allocator allocator) { }

	private void InsertIntoPlayerLoop() { }

	public static void InstanceOcclusionTest(RenderGraph renderGraph, in OcclusionCullingSettings settings, ReadOnlySpan<SubviewOcclusionTest> subviewOcclusionTests) { }

	internal static bool IsEnabled() { }

	internal static bool IsForcedOnViaCommandLine() { }

	internal static bool IsGPUResidentDrawerSupportedBySRP(GPUResidentDrawerSettings settings, out string message, out LogType severity) { }

	public static bool IsInstanceOcclusionCullingEnabled() { }

	internal static bool IsOcclusionForcedOnViaCommandLine() { }

	internal static bool IsProjectSupported() { }

	internal static bool IsProjectSupported(out string message, out LogType severity) { }

	internal static void LogMessage(string message, LogType severity) { }

	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera) { }

	private void OnBeginContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	private void OnEndCameraRendering(ScriptableRenderContext context, Camera camera) { }

	private void OnEndContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	public static void OnSetupAmbientProbe() { }

	public static void PostCullBeginCameraRendering(RenderRequestBatcherContext context) { }

	private void PostPostLateUpdate() { }

	private static void PostPostLateUpdateStatic() { }

	private void ProcessCameras(NativeArray<EntityId> changedIDs, NativeArray<EntityId> destroyedIDs) { }

	private void ProcessLODGroups(NativeArray<EntityId> changedID, NativeArray<EntityId> destroyed, NativeArray<EntityId> transformedID) { }

	private void ProcessMaterials(NativeArray<EntityId> destroyedID, NativeArray<EntityId> unsupportedMaterials) { }

	private void ProcessMeshes(NativeArray<EntityId> destroyedID) { }

	private void ProcessRendererMaterialAndMeshChanges(NativeArray<EntityId> excludedRenderers, NativeArray<EntityId> changedMaterials, NativeArray<GPUDrivenPackedMaterialData> changedPackedMaterialDatas, NativeArray<EntityId> changedMeshes) { }

	private void ProcessRenderers(TypeDispatchData rendererChanges, NativeArray<EntityId> unsupportedRenderers) { }

	private static void Recreate(GPUResidentDrawerSettings settings) { }

	internal static void Reinitialize() { }

	public static void ReinitializeIfNeeded() { }

	private void RemoveFromPlayerLoop() { }

	public static void RenderDebugOccluderOverlay(RenderGraph renderGraph, DebugDisplayGPUResidentDrawer debugSettings, Vector2 screenPos, float maxHeight, TextureHandle colorBuffer) { }

	public static void RenderDebugOcclusionTestOverlay(RenderGraph renderGraph, DebugDisplayGPUResidentDrawer debugSettings, int viewInstanceID, TextureHandle colorBuffer) { }

	private JobHandle ScheduleQueryMeshInstancesJob(NativeArray<EntityId> sortedMeshIDs, NativeList<InstanceHandle> instances) { }

	private JobHandle ScheduleQueryRendererGroupInstancesJob(NativeArray<EntityId> rendererGroupIDs, NativeArray<InstanceHandle> instances) { }

	private JobHandle ScheduleQueryRendererGroupInstancesJob(NativeArray<EntityId> rendererGroupIDs, NativeList<InstanceHandle> instances) { }

	private JobHandle ScheduleQueryRendererGroupInstancesJob(NativeArray<EntityId> rendererGroupIDs, NativeArray<Int32> instancesOffset, NativeArray<Int32> instancesCount, NativeList<InstanceHandle> instances) { }

	[CompilerGenerated]
	internal static void set_ForceOcclusion(bool value) { }

	[CompilerGenerated]
	internal static void set_MaintainContext(bool value) { }

	private void TransformInstances(NativeArray<InstanceHandle> instances, NativeArray<Matrix4x4> localToWorldMatrices) { }

	public static void UpdateInstanceOccluders(RenderGraph renderGraph, in OccluderParameters occluderParameters, ReadOnlySpan<OccluderSubviewUpdate> occluderSubviewUpdates) { }

}

