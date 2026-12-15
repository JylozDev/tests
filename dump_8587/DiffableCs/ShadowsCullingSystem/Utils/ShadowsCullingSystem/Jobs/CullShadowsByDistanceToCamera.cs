namespace Utils.ShadowsCullingSystem.Jobs;

[BurstCompile]
public struct CullShadowsByDistanceToCamera : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<Bounds> RenderersBounds; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<ShadowCastingMode> RenderersDefaultCastingMode; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<ShadowCastingMode> RenderersCurrentCastingMode; //Field offset: 0x20
	[ReadOnly]
	public float3 CameraPosition; //Field offset: 0x30
	[ReadOnly]
	public float ShadowsCullDistanceSq; //Field offset: 0x3C
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToEnable; //Field offset: 0x40
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToDisable; //Field offset: 0x48

	public override void Execute(int index) { }

}

