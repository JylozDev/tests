namespace Utils.RenderersCullingSystem.Jobs;

[BurstCompile]
public struct CullObjectsByScreenSize : IJobParallelFor
{
	[ReadOnly]
	public float CameraFieldOfView; //Field offset: 0x0
	[ReadOnly]
	public float2 CameraPositionXZ; //Field offset: 0x4
	[ReadOnly]
	public float CullScreenSizeMinDistance; //Field offset: 0xC
	[ReadOnly]
	public float CullScreenSize; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<Single> RenderersSize; //Field offset: 0x18
	[ReadOnly]
	public NativeArray<float2> RenderersPositionXZ; //Field offset: 0x28
	public NativeArray<Boolean> RenderersCulled; //Field offset: 0x38
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToEnable; //Field offset: 0x48
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToDisable; //Field offset: 0x50

	public override void Execute(int index) { }

}

