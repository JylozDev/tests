namespace Utils.InstancedRendering;

public abstract class InstancedRendererBase : IDisposable
{
	private const int _instancesCullingPartitionSize = 1024; //Field offset: 0x0
	private const float _crossFadeDistance = 5; //Field offset: 0x0
	private const float _nearCullDistanceFadeDistance = 10; //Field offset: 0x0
	[CompilerGenerated]
	private JobHandle <JobHandle>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <CurrentlyRenderedInstancesCount>k__BackingField; //Field offset: 0x20
	protected readonly Int32[] MaxInstancesVisibleInRuntimePerPrototype; //Field offset: 0x28
	protected readonly List<InstancedPrototype> InstancedPrototypes; //Field offset: 0x30
	protected readonly uint RenderingLayerMask; //Field offset: 0x38
	protected readonly NativeArray<Instance>[] VisibleInstances; //Field offset: 0x40
	protected readonly NativeArray<Int32>[] LodStartsPerPrototype; //Field offset: 0x48
	protected readonly NativeArray<Int32>[] LodCountsPerPrototype; //Field offset: 0x50
	protected readonly NativeArray<Bounds>[] LodBoundsPerPrototype; //Field offset: 0x58
	protected readonly NativeArray<Instance>[] ShadowVisibleInstances; //Field offset: 0x60
	protected readonly NativeArray<Int32>[] ShadowLodStartsPerPrototype; //Field offset: 0x68
	protected readonly NativeArray<Int32>[] ShadowLodCountsPerPrototype; //Field offset: 0x70
	protected readonly NativeArray<Bounds>[] ShadowLodBoundsPerPrototype; //Field offset: 0x78
	protected readonly bool IsShadowsEnabled; //Field offset: 0x80
	protected Camera Camera; //Field offset: 0x88
	private readonly float _distanceForLodCalculations; //Field offset: 0x90
	private readonly bool _isLodCrossFadeEnabled; //Field offset: 0x94
	private readonly float _visibleDistanceFactor; //Field offset: 0x98
	private readonly int _prototypesCount; //Field offset: 0x9C
	private readonly List<OrientedBoundingRect> _dynamicCullingRects; //Field offset: 0xA0
	private NativeList<OrientedBoundingRect> _nativeDynamicCullingRects; //Field offset: 0xA8
	private readonly NativeArray<Single>[] _maxVisibleDistancePerLodPerPrototype; //Field offset: 0xB0
	private readonly bool _sortInstancesFrontToBack; //Field offset: 0xB8
	private readonly CameraPlanes _cameraPlanes; //Field offset: 0xC0
	private NativeList<Plane> _shadowPlanes; //Field offset: 0xC8
	private NativeArray<JobHandle> _combinedJobHandle; //Field offset: 0xD0
	private readonly NativeArray<Int32>[] _countsPerPartitionPerLodPerPrototype; //Field offset: 0xE0
	private readonly NativeArray<Int32>[] _writeOffsetsPerPartitionPerLodPerPrototype; //Field offset: 0xE8
	private readonly NativeArray<Bounds>[] _boundsPerPartitionPerLodPerPrototype; //Field offset: 0xF0
	private readonly NativeArray<Int32>[] _shadowCountsPerPartitionPerLodPerPrototype; //Field offset: 0xF8
	private readonly NativeArray<Int32>[] _shadowWriteOffsetsPerPartitionPerLodPerPrototype; //Field offset: 0x100
	private readonly NativeArray<Bounds>[] _shadowBoundsPerPartitionPerLodPerPrototype; //Field offset: 0x108
	private readonly NativeArray<InstanceDrawData>[] _emptyDrawDataPerPrototype; //Field offset: 0x110
	private bool _batchesPrepared; //Field offset: 0x118

	protected Camera CameraForDrawCalls
	{
		 get { } //Length: 122
	}

	public int CurrentlyRenderedInstancesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private JobHandle JobHandle
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected InstancedRendererBase(List<InstancedPrototype> instancedPrototypes, List<OrientedBoundingRect> dynamicCullingRects, bool isLodCrossFadeEnabled, bool isShadowsEnabled, float visibleDistanceFactor, float distanceForLodCalculations, uint renderingLayerMask, bool sortInstancesFrontToBack) { }

	private void CalculateVisibilityDistance(int maxLodIndex, float lodBias, int prototypeIndex, out float visibleDistance, out NativeArray<Single>& maxVisibleDistancePerLod) { }

	private static void ClearVisibilityState(NativeArray<Int32> lodStarts, NativeArray<Int32> lodCounts, NativeArray<Bounds> lodBounds) { }

	protected abstract void ConfigureSortFrontToBackJob(int prototypeIndex, bool isShadowPass, ref SortFrontToBackJob sortFrontToBackJob) { }

	protected abstract void ConfigureWriteInstancesJob(int prototypeIndex, bool sortInstancesFrontToBack, bool isShadowPass, ref WriteInstancesJob writeInstancesJob) { }

	public override void Dispose() { }

	protected abstract void Draw() { }

	public abstract void DrawGizmos() { }

	private static void EnsureCullingTempArraysCapacity(int prototypeIndex, int requiredLength, NativeArray<Int32>[] countsPerPartitionPerLodPerPrototype, NativeArray<Int32>[] writeOffsetsPerPartitionPerLodPerPrototype, NativeArray<Bounds>[] boundsPerPartitionPerLodPerPrototype) { }

	private static NativeArray<Instance> EnsureVisibleInstancesCapacity(NativeArray<Instance> instances, int requiredLength) { }

	protected Camera get_CameraForDrawCalls() { }

	[CompilerGenerated]
	public int get_CurrentlyRenderedInstancesCount() { }

	[CompilerGenerated]
	public JobHandle get_JobHandle() { }

	private static int GetInstancesCullingPartitionCount(int instancesCount) { }

	protected abstract ReadOnly<Single> GetLodSwitchOffsetFactorsPerPrototype(int prototypeIndex) { }

	public abstract Material[] GetMaterials() { }

	private int GetMaxInstancesVisibleInRuntime(int2[] distanceToMaxInstancesVisibleInRuntime, float2 visibleDistance, float visibleDistanceFactor) { }

	private void GetPerPrototypeData(int prototypeIndex, out ReadOnly<float4> positionsAndScalesPerPrototype, out ReadOnly<Single> lodSwitchOffsetFactorsPerPrototype) { }

	protected abstract ReadOnly<float4> GetPositionsAndScalesPerPrototype(int prototypeIndex) { }

	protected int GetVisibleInstancesCapacity(int sourceInstancesCapacity, int lodsCount) { }

	public void LateUpdate() { }

	public bool PrototypeDistancesAreSame(Span<float2> visibleDistance, Span<Single> lodSwitchOffsetHalfDistance) { }

	private JobHandle ScheduleCullingPass(int prototypeIndex, int maxLodIndex, float lodBias, float3 cameraPosition, ReadOnly<float4> positionsAndScalesPerPrototype, ReadOnly<Single> lodSwitchOffsetFactorsPerPrototype, float cullDistance, float forwardPassCullDistance, bool useShadowPlanes, NativeArray<Instance> visibleInstances, NativeArray<Int32> lodStarts, NativeArray<Int32> lodCounts, NativeArray<Bounds> lodBounds, NativeArray<Int32> counts, NativeArray<Int32> writeOffsets, NativeArray<Bounds> partitionBounds, NativeArray<Single> maxVisibleDistancePerLod, int cullingPartitionCount, int cullingTempArraysLength, int emptyDrawDataPerPrototypeStartIndex) { }

	private JobHandle ScheduleInstancesCulling(int maxLodFromSettings, float lodBias, Light mainLight, float shadowsDistance) { }

	[CompilerGenerated]
	protected void set_CurrentlyRenderedInstancesCount(int value) { }

	[CompilerGenerated]
	private void set_JobHandle(JobHandle value) { }

	public void Update(int maxLodFromSettings, float lodBias, Light mainLight, float shadowsDistance) { }

	private void UpdateShadowPlanes(Light mainLight, float shadowsDistance) { }

}

