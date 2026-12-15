namespace Utils.SoftwareOcclusionCulling.Jobs;

[BurstCompile]
public struct CullOccludeesShadowsWithOcclusionBuffer : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<Plane> ShadowCameraPlanes; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<Plane> CameraPlanes; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<OcclusionObject> Occludees; //Field offset: 0x20
	[ReadOnly]
	public NativeArray<Bounds> OccludeesBounds; //Field offset: 0x30
	[ReadOnly]
	public NativeArray<Boolean> RenderersShadowVisible; //Field offset: 0x40
	[ReadOnly]
	public float4x4 CameraViewProjection; //Field offset: 0x50
	[ReadOnly]
	public float FarClipPlane; //Field offset: 0x90
	[ReadOnly]
	public float NearClipPlane; //Field offset: 0x94
	[ReadOnly]
	public int2 OcclusionBufferSize0; //Field offset: 0x98
	[ReadOnly]
	public float2 OcclusionViewportSize0; //Field offset: 0xA0
	[ReadOnly]
	public NativeArray<Single> OcclusionBuffer0; //Field offset: 0xA8
	[ReadOnly]
	public int2 OcclusionBufferSize1; //Field offset: 0xB8
	[ReadOnly]
	public float2 OcclusionViewportSize1; //Field offset: 0xC0
	[ReadOnly]
	public NativeArray<Single> OcclusionBuffer1; //Field offset: 0xC8
	[ReadOnly]
	public int2 OcclusionBufferSize2; //Field offset: 0xD8
	[ReadOnly]
	public float2 OcclusionViewportSize2; //Field offset: 0xE0
	[ReadOnly]
	public NativeArray<Single> OcclusionBuffer2; //Field offset: 0xE8
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToEnableShadows; //Field offset: 0xF8
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToDisableShadows; //Field offset: 0x100

	public override void Execute(int index) { }

}

