namespace Utils.InstancedRendering.SharedJobs;

[BurstCompile]
public struct InstancesCullingFrustumCountingJob : IJobParallelFor
{
	[ReadOnly]
	public float CrossFadeDistance; //Field offset: 0x0
	[ReadOnly]
	public float3 CameraPosition; //Field offset: 0x4
	[ReadOnly]
	public NativeArray<Plane> CameraPlanes; //Field offset: 0x10
	[ReadOnly]
	public NativeList<Plane> ShadowPlanes; //Field offset: 0x20
	[ReadOnly]
	public bool UseShadowPlanes; //Field offset: 0x28
	[ReadOnly]
	public float CullDistance; //Field offset: 0x2C
	[ReadOnly]
	public float LodBias; //Field offset: 0x30
	[ReadOnly]
	public ReadOnly<float4> PositionsAndScales; //Field offset: 0x38
	[ReadOnly]
	public ReadOnly<Single> LodSwitchOffsetFactors; //Field offset: 0x48
	[ReadOnly]
	public Bounds Bounds; //Field offset: 0x58
	[ReadOnly]
	public bool IsLodsWithCrossFade; //Field offset: 0x70
	[ReadOnly]
	public NativeArray<Single> MaxVisibleDistancePerLod; //Field offset: 0x78
	[ReadOnly]
	public int MaxLod; //Field offset: 0x88
	[ReadOnly]
	public float4 GrassPrototypeRectMinMax; //Field offset: 0x8C
	[ReadOnly]
	public NativeList<OrientedBoundingRect> DynamicRects; //Field offset: 0xA0
	[ReadOnly]
	public int InstancePartitionSize; //Field offset: 0xA8
	[NativeDisableParallelForRestriction]
	public NativeArray<Int32> Counts; //Field offset: 0xB0
	[NativeDisableParallelForRestriction]
	public NativeArray<Bounds> PartitionBounds; //Field offset: 0xC0

	private void CountInstance(int offsetIndex, Bounds bounds) { }

	private void CountVisibleInstance(int index, int baseIndex, int lodCount) { }

	public override void Execute(int partitionIndex) { }

}

