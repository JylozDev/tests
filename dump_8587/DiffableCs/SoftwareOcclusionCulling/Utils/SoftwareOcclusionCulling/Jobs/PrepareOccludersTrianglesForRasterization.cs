namespace Utils.SoftwareOcclusionCulling.Jobs;

[BurstCompile]
public struct PrepareOccludersTrianglesForRasterization : IJobParallelFor
{
	[ReadOnly]
	public float NearClip; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<float4> FrustumPlanes; //Field offset: 0x8
	[ReadOnly]
	public NativeArray<Plane> Planes; //Field offset: 0x18
	[ReadOnly]
	public float4x4 CameraView; //Field offset: 0x28
	[ReadOnly]
	public float4x4 CameraProjection; //Field offset: 0x68
	[ReadOnly]
	public float4x4 OcclusionBufferViewport; //Field offset: 0xA8
	[ReadOnly]
	public int2 OcclusionBufferSize; //Field offset: 0xE8
	[ReadOnly]
	public int2 OcclusionBufferBucketSize; //Field offset: 0xF0
	[ReadOnly]
	public NativeArray<int2> BucketsXStartEnd; //Field offset: 0xF8
	[ReadOnly]
	public NativeArray<float3> OccluderVertices; //Field offset: 0x108
	[ReadOnly]
	public NativeArray<int3> OccluderIndices; //Field offset: 0x118
	[ReadOnly]
	public NativeArray<Boolean> OccluderPerformBackFaceCulling; //Field offset: 0x128
	[ReadOnly]
	public NativeArray<int2> ChunkIndexStartAndCount; //Field offset: 0x138
	[ReadOnly]
	public NativeArray<Bounds> ChunkBounds; //Field offset: 0x148
	[WriteOnly]
	public OcclusionBufferBucketsParallelWriters Buckets; //Field offset: 0x158

	public override void Execute(int index) { }

}

