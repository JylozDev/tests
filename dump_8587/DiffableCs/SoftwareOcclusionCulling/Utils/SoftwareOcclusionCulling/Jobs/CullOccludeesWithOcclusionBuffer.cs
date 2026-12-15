namespace Utils.SoftwareOcclusionCulling.Jobs;

[BurstCompile]
public struct CullOccludeesWithOcclusionBuffer : IJobParallelFor
{
	[ReadOnly]
	public float AlwaysShowRenderersInRadius; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<Plane> CameraPlanes; //Field offset: 0x8
	[ReadOnly]
	public NativeArray<OcclusionObject> Occludees; //Field offset: 0x18
	[ReadOnly]
	public float4x4 CameraViewProjection; //Field offset: 0x28
	[ReadOnly]
	public float3 CameraPosition; //Field offset: 0x68
	[ReadOnly]
	public float FarClipPlane; //Field offset: 0x74
	[ReadOnly]
	public float NearClipPlane; //Field offset: 0x78
	[ReadOnly]
	public NativeArray<OccludeeScreenSizeCullingMode> OccludeesScreenSizeCullingMode; //Field offset: 0x80
	[ReadOnly]
	public float CameraFieldOfView; //Field offset: 0x90
	[ReadOnly]
	public float OrdinaryObjectsCullScreenSize; //Field offset: 0x94
	[ReadOnly]
	public float OrdinaryObjectsCullScreenSizeMinDistance; //Field offset: 0x98
	[ReadOnly]
	public float HidingObjectsCullScreenSize; //Field offset: 0x9C
	[ReadOnly]
	public float HidingObjectsCullScreenSizeMinDistance; //Field offset: 0xA0
	[ReadOnly]
	public int2 OcclusionBufferSize0; //Field offset: 0xA4
	[ReadOnly]
	public float2 OcclusionViewportSize0; //Field offset: 0xAC
	[ReadOnly]
	public NativeArray<Single> OcclusionBuffer0; //Field offset: 0xB8
	[ReadOnly]
	public int2 OcclusionBufferSize1; //Field offset: 0xC8
	[ReadOnly]
	public float2 OcclusionViewportSize1; //Field offset: 0xD0
	[ReadOnly]
	public NativeArray<Single> OcclusionBuffer1; //Field offset: 0xD8
	[ReadOnly]
	public int2 OcclusionBufferSize2; //Field offset: 0xE8
	[ReadOnly]
	public float2 OcclusionViewportSize2; //Field offset: 0xF0
	[ReadOnly]
	public NativeArray<Single> OcclusionBuffer2; //Field offset: 0xF8
	[ReadOnly]
	public NativeArray<Boolean> RenderersVisible; //Field offset: 0x108
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToEnable; //Field offset: 0x118
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToDisable; //Field offset: 0x120

	public override void Execute(int index) { }

}

