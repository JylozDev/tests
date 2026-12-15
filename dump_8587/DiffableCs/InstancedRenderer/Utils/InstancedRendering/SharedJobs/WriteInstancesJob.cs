namespace Utils.InstancedRendering.SharedJobs;

[BurstCompile]
public struct WriteInstancesJob : IJobParallelFor
{
	[ReadOnly]
	public float CrossFadeDistance; //Field offset: 0x0
	[ReadOnly]
	public float NearCullDistanceFadeDistance; //Field offset: 0x4
	[ReadOnly]
	public float3 CameraPosition; //Field offset: 0x8
	[ReadOnly]
	public NativeArray<Plane> CameraPlanes; //Field offset: 0x18
	[ReadOnly]
	public NativeList<Plane> ShadowPlanes; //Field offset: 0x28
	[ReadOnly]
	public bool UseShadowPlanes; //Field offset: 0x30
	[ReadOnly]
	public float CullDistance; //Field offset: 0x34
	[ReadOnly]
	public float ForwardPassCullDistance; //Field offset: 0x38
	[ReadOnly]
	public float LodBias; //Field offset: 0x3C
	[ReadOnly]
	public ReadOnly<float4> PositionsAndScales; //Field offset: 0x40
	[ReadOnly]
	public ReadOnly<Single> LodSwitchOffsetFactors; //Field offset: 0x50
	[ReadOnly]
	public Bounds Bounds; //Field offset: 0x60
	[ReadOnly]
	public bool IsLodsWithCrossFade; //Field offset: 0x78
	[ReadOnly]
	public bool IsSmoothAppear; //Field offset: 0x79
	[ReadOnly]
	public NativeArray<Single> MaxVisibleDistancePerLod; //Field offset: 0x80
	[ReadOnly]
	public int MaxLod; //Field offset: 0x90
	[ReadOnly]
	public float4 GrassPrototypeRectMinMax; //Field offset: 0x94
	[ReadOnly]
	public NativeList<OrientedBoundingRect> DynamicRects; //Field offset: 0xA8
	[ReadOnly]
	public int InstancePartitionSize; //Field offset: 0xB0
	[NativeDisableParallelForRestriction]
	public NativeArray<Int32> WriteOffsets; //Field offset: 0xB8
	[ReadOnly]
	public bool WriteVisibleInstances; //Field offset: 0xC8
	[NativeDisableParallelForRestriction]
	public NativeArray<Instance> VisibleInstances; //Field offset: 0xD0
	[ReadOnly]
	public bool WriteDrawData; //Field offset: 0xE0
	[NativeDisableParallelForRestriction]
	public NativeArray<InstanceDrawData> DrawData; //Field offset: 0xE8

	private float ApplyCullFade(float distance, float lodFade) { }

	public override void Execute(int partitionIndex) { }

	private void WriteInstance(int offsetIndex, int instanceId, float distance, float lodFade) { }

	private void WriteVisibleInstance(int index, int baseIndex, int lodCount) { }

}

