namespace Utils.SoftwareOcclusionCulling.OccludersRenderers;

public class OccluderRenderer
{
	private NativeArray<float3> _occluderVertices; //Field offset: 0x10
	private NativeArray<int3> _occluderIndices; //Field offset: 0x20
	private NativeArray<Boolean> _occluderPerformBackFaceCulling; //Field offset: 0x30
	private NativeArray<int2> _chunkIndexStartAndCount; //Field offset: 0x40
	private NativeArray<Bounds> _chunkBounds; //Field offset: 0x50
	public readonly NativeList<OccluderTriangleRasterizationData>[] OccludersTriangleRasterizationDatasBuckets; //Field offset: 0x60

	public OccluderRenderer(SoftwareOcclusionCullingData data, int bucketsCount) { }

	public void ClearPerFrameData() { }

	public void Dispose(JobHandle jobHandle) { }

	public JobHandle ScheduleTransform(float nearClip, NativeArray<float4> frustumPlanes, NativeArray<Plane> planes, float4x4 cameraView, float4x4 cameraProjection, float4x4 occlusionBufferViewport, int2 occlusionBufferSize, int2 occlusionBufferBucketSize, NativeArray<int2> bucketsXStartEnd) { }

}

